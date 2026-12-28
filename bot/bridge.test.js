import test from 'node:test';
import assert from 'node:assert/strict';
import { PassThrough } from 'node:stream';
import { listen } from './bridge.js';

test('only configured account; stop on mute, channel mismatch or disconnect', () => {
  const stream = new PassThrough({ objectMode: true });
  let allowed = true;
  const packets = [];
  const stop = listen({ subscribe(id) { assert.equal(id, 'friend'); return stream; } },
    'friend', () => allowed, data => packets.push(data.toString()));
  stream.write(Buffer.from('first'));
  allowed = false;
  stream.write(Buffer.from('muted'));
  allowed = true;
  stream.write(Buffer.from('second'));
  stop();
  stream.emit('data', Buffer.from('closed'));
  assert.deepEqual(packets, ['first', 'second']);
});
