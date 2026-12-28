import { sender } from '../bot/bridge.js';
import { createSocket } from 'node:dgram';
const socket = createSocket('udp4');
await new Promise(resolve => socket.bind(0, '127.0.0.1', resolve));
const pending = [];
const send = data => pending.push(new Promise((resolve, reject) =>
  socket.send(data, Number(process.argv[2]), '127.0.0.1', error => error ? reject(error) : resolve())));
const opus = Buffer.from(process.argv[3], 'base64');
sender(Buffer.alloc(32, 1), send)(opus);
const now = Date.now;
Date.now = () => now() - 1000;
sender(Buffer.alloc(32), send)(opus);
Date.now = now;
const bridge = sender(Buffer.alloc(32), data => { send(data); send(data); });
bridge();
bridge(opus);
await Promise.all(pending);
socket.close();
