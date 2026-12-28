import { Client, GatewayIntentBits, ChannelType, PermissionFlagsBits } from 'discord.js';
import { joinVoiceChannel, VoiceConnectionStatus as Status } from '@discordjs/voice';
import { createSocket } from 'node:dgram';
import { randomBytes } from 'node:crypto';
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { sender, listen, makeDecoder, decode } from './bridge.js';

const file = name => new URL(name, import.meta.url);
let settings;
try { settings = JSON.parse(readFileSync(file('settings.json'), 'utf8').replace(/^\uFEFF/, '')); }
catch { console.error('Проверьте bot/settings.json (формат JSON).'); process.exit(1); }
const { token, channelId, userId } = settings;
if (![channelId, userId].every(id => typeof id === 'string' && /^\d{16,20}$/.test(id)) || !token) {
  console.error('Укажите token, channelId и userId строками в settings.json.'); process.exit(1);
}
const keyFile = file('bridge.key');
if (!existsSync(keyFile)) writeFileSync(keyFile, randomBytes(32), { flag: 'wx', mode: 0o600 });
const key = readFileSync(keyFile);
if (key.length !== 32) throw Error('Удалите повреждённый bridge.key и перезапустите бота и игру.');
const socket = createSocket('udp4');
socket.on('error', () => console.warn('Ошибка локального UDP.'));
const send = sender(key, packet => socket.send(packet, 27414, '127.0.0.1'));
const decoder = await makeDecoder();
let packets = 0, frames = 0, errors = 0, peak = 0;
function audio(opus) {
  packets++;
  try {
    const pcm = decode(decoder, opus);
    for (const sample of pcm) peak = Math.max(peak, Math.abs(sample));
    frames += pcm.length / 240;
    send(pcm);
  } catch { errors++; }
}
// Test packets have a separate authenticated type, accepted only in the F8 preview.
process.stdin.setEncoding('utf8');
let tone;
process.stdin.on('data', line => {
  if (line.trim().toLowerCase() !== 'test' || tone) return;
  console.log('Через 10 секунд: три сигнала. Вернитесь в игру и включите проверку микрофона F8.');
  tone = setTimeout(() => {
    let tick = 0;
    tone = setInterval(() => {
      const offset = (tick % 80) * 240;
      if (offset < 9600) send(Float32Array.from({ length: 240 }, (_, j) => {
        const n = offset + j;
        return 0.06 * Math.sin(n * Math.PI / 20) * Math.min(1, n/240, (9600-n)/240);
      }), true);
      if (++tick === 240) { clearInterval(tone); tone = null; }
    }, 10);
  }, 10000);
});
const client = new Client({ intents: [GatewayIntentBits.Guilds, GatewayIntentBits.GuildVoiceStates] });
client.on('error', () => console.warn('Ошибка подключения к Discord.'));
let active;
function disconnect() {
  if (!active) return;
  const { connection, stop } = active;
  active = null;
  stop();
  if (connection.state.status !== Status.Destroyed) connection.destroy();
}
function sync() {
  const channel = client.channels.cache.get(channelId);
  const guild = channel?.guild;
  const present = id => guild?.voiceStates.cache.get(id)?.channelId === channelId;
  if (!client.isReady() || channel?.type !== ChannelType.GuildVoice || !guild?.available || !present(userId)) {
    disconnect(); return;
  }
  if (!channel.permissionsFor(client.user)?.has([PermissionFlagsBits.ViewChannel, PermissionFlagsBits.Connect])) {
    disconnect(); console.warn('Боту нужны права просмотра канала и подключения.'); return;
  }
  if (active && (active.connection.state.status === Status.Destroyed ||
      (active.connection.state.status !== Status.Ready && Date.now() - active.progress > 20000))) disconnect();
  if (active) return;
  const connection = joinVoiceChannel({ channelId, guildId: guild.id, adapterCreator: guild.voiceAdapterCreator,
    selfDeaf: false, selfMute: true });
  connection.on('error', () => console.warn('Ошибка голосового соединения Discord.'));
  const ready = () => client.isReady() && guild.available && connection.state.status === Status.Ready &&
    present(client.user.id) && present(userId);
  const allowed = () => ready() && !guild.voiceStates.cache.get(userId).mute;
  active = { connection, ready, progress: Date.now(), stop: listen(connection.receiver, userId, allowed, audio) };
  connection.on('stateChange', (_, state) => {
    if (active?.connection !== connection) return;
    if (state.status === Status.Ready) console.log('Канал подключён. Говорите для проверки уровня. Для проверки звука F8 введите test и нажмите Enter.');
    if (state.status === Status.Ready || _.status === Status.Ready) active.progress = Date.now();
  });
}
client.on('voiceStateUpdate', (old, state) => {
  if (state.id === userId || state.id === client.user.id) sync();
});
client.once('clientReady', () => {
  console.log('Бот запущен. Войдите в указанный голосовой канал. Для остановки нажмите Ctrl+C.');
  if (client.user.id === userId || client.channels.cache.get(channelId)?.type !== ChannelType.GuildVoice) {
    console.error('Проверьте ID игрока, ID обычного голосового канала и доступ бота.'); process.exit(1);
  }
  sync();
  setInterval(sync, 3000);
  setInterval(() => {
    if (active?.ready()) {
      const level = peak > 0.00003 ? `${Math.round(20 * Math.log10(peak))} dBFS` : 'тишина';
      console.log(`Discord за 5 с: пакеты ${packets}, звук ${frames*10} мс, пик ${level}, ошибки декодера ${errors}`);
    }
    packets = frames = errors = peak = 0;
  }, 5000);
  setInterval(() => { if (active?.ready()) send(); }, 250);
});
process.on('SIGINT', () => { disconnect(); client.destroy(); process.exit(0); });
client.login(token).catch(() => { console.error('Не удалось войти. Проверьте токен бота и сеть.'); process.exit(1); });
