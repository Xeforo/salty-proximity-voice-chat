import { createHmac } from 'node:crypto';

export function sender(key, send) {
  let last = 0;
  return (opus = Buffer.alloc(0)) => {
    if (opus.length > 1275) return;
    const body = Buffer.alloc(8 + opus.length);
    last = Math.max(last + 1, Date.now() * 1000);
    body.writeBigInt64LE(BigInt(last));
    opus.copy(body, 8);
    send(Buffer.concat([body, createHmac('sha256', key).update(body).digest()]));
  };
}

export function listen(receiver, userId, allowed, send) {
  let stopped = false, stream, retry;
  function subscribe() {
    stream = receiver.subscribe(userId);
    stream.on('data', opus => {
      if (!stopped && allowed() && opus.length) send(opus);
    });
    stream.on('error', () => console.warn('Ошибка приёма Discord, повторное подключение…'));
    stream.once('close', () => {
      if (!stopped) retry = setTimeout(subscribe, 500);
    });
  }
  subscribe();
  return () => { stopped = true; clearTimeout(retry); stream.destroy(); };
}
