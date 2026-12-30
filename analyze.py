#!/usr/bin/env python3
"""Read one or two local SaltyProximityVoiceChat session directories. Python 3.9+."""
import argparse
import csv
import math
from collections import Counter, defaultdict
from datetime import datetime
from pathlib import Path


def stats(label, values, scale=1000, unit='мс'):
    if not values:
        return
    ordered = sorted(values)
    def percentile(p):
        return ordered[math.ceil(p * len(ordered)) - 1] / scale
    print(f'  {label}: p50={percentile(.5):.3f}, p95={percentile(.95):.3f}, '
          f'p99={percentile(.99):.3f}, max={percentile(1):.3f} {unit} (n={len(values)})')


def read(folder):
    files = sorted(folder.glob('events-*.csv'))
    if not files:
        raise SystemExit(f'В {folder} нет events-*.csv')
    print(f'\n{folder.name}')
    if (folder / 'summary.txt').is_file():
        print((folder / 'summary.txt').read_text(encoding='utf-8-sig').strip())
    if files[0].stem != 'events-0001':
        print('ВНИМАНИЕ: начало журнала удалено ротацией. Ниже только оставшаяся часть.')
    totals = Counter()
    metrics = defaultdict(list)
    connections = defaultdict(Counter)
    packets = defaultdict(lambda: {'tx': [], 'rx': []})
    previous = {}
    start = None
    for path in files:
        with path.open(encoding='utf-8-sig', newline='') as stream:
            header = stream.readline().strip().split(',')
            if len(header) < 3 or header[0] not in ('# SaltyProximityVoiceChat', '# SaltyProximityChat') or header[1] != '1':
                raise SystemExit(f'Неизвестный формат: {path}')
            start = datetime.fromisoformat(header[2][:26])
            rows = csv.reader(stream)
            next(rows, None)
            for row in rows:
                try:
                    tick, event, peer, *args, detail = row
                    tick, peer = int(tick), int(peer)
                    a, b, c, d, e, f = map(int, args)
                except ValueError:
                    totals['unreadable'] += 1
                    continue
                totals[event] += 1
                if peer:
                    connections[peer][event] += 1
                if event == 'update':
                    for label, value in zip(['Кадр игры', 'Весь Update мода', 'Поиск и опрос', 'Приём', 'Захват и отправка'], [a, b, c, d, e]):
                        metrics[label].append(value)
                elif event == 'capture':
                    metrics['Чтение и обработка микрофона'].append(a)
                    metrics['Opus encode'].append(b)
                    metrics['Остаток в микрофоне'].append(c * 1000 / 48)
                    totals['silent_frames'] += d == 0
                    totals['clipped_samples'] += f
                elif event == 'mic_level':
                    totals['auto_level_probes'] += int(e != 0)
                    if a > 0 and f > 0:
                        metrics['Изменение уровня после фильтра микрофона, дБ'].append(20000 * math.log10(f / a))
                    if a > 0 and b > 0:
                        metrics['Микрофон до обработки, дБFS'].append(20000 * math.log10(a / 32767))
                        metrics['Микрофон после обработки, дБFS'].append(20000 * math.log10(b / 32767))
                        if a >= 246 and c > 0:
                            metrics['Изменение относительно ручного усиления при входе от −42 дБFS, дБ'].append(20000 * math.log10(b * 100 / (a * c)))
                elif event in ('mic_first', 'mic_start', 'speaker_start'):
                    metrics[event].append(a)
                elif event == 'tx':
                    if e:
                        connections[peer]['shout_tx_frames'] += 1
                    metrics['Вызов отправки'].append(d)
                    if c == 1:
                        packets[peer]['tx'].append((a, tick))
                    else:
                        totals[f'send_error_{c}'] += 1
                elif event == 'rx':
                    if e:
                        connections[peer]['shout_rx_frames'] += 1
                    packets[peer]['rx'].append((a, tick))
                    if c >= 0:
                        metrics[f'P{peer} Steam → Update'].append(c)
                    if peer in previous:
                        seq, arrival = previous[peer]
                        if (a - seq) % 65536 == 1 and 0 <= d - arrival < 250000:
                            metrics[f'P{peer} отклонение интервала от 10 мс'].append(abs(d - arrival - 10000))
                    previous[peer] = a, d
                elif event == 'decode':
                    metrics['Opus decode с компенсацией'].append(b)
                    metrics['Запись в буфер'].append(c)
                    connections[peer]['missing'] += d
                    connections[peer]['concealed'] += e
                elif event == 'steam' and a == 3:
                    if b >= 0:
                        metrics[f'P{peer} Steam RTT'].append(b * 1000)
                    if c >= 0:
                        metrics[f'P{peer} очередь Steam'].append(c)
                elif event == 'environment':
                    connections[peer]['blocked_probes'] += int(a > 0)
                    connections[peer]['opening_probes'] += int(b > 0)
                    connections[peer]['reflection_probes'] += int(d > 0)
                    connections[peer]['underwater_probes'] += int(e > 0)
                    metrics[f'P{peer} проверка окружения'].append(f)
                elif event == 'output':
                    totals[f'output:{detail}'] += 1
                elif event == 'stereo':
                    label = f'P{peer} {detail}'
                    totals[f'{label} каналов: {a}'] += 1
                    if a == 1:
                        totals['mono_callback'] += 1
                    if max(d, e) > 10:
                        if abs(b) >= 500 and a >= 2:
                            side = 'справа' if b > 0 else 'слева'
                            near, far = (e, d) if b > 0 else (d, e)
                            metrics[f'{label} {side}, разница уровней, дБ'].append(20000 * math.log10(max(1, near) / max(1, far)))
                        metrics[f'{label} RMS отражений, % шкалы'].append(f * 100000 / 32768)
                elif event == 'playout':
                    metrics[f'P{peer} порог запуска буфера'].append(b * 1000)
                    if c:
                        kind = 'проверка' if not peer else 'зов' if e else 'речь рядом'
                        metrics[f'P{peer} выходной пик ({kind}), % шкалы'].append(c * 100000 / 32768)
                elif event == 'buffer':
                    connections[peer]['trimmed_samples'] += c
                    connections[peer]['rapid_restarts'] += e
                    metrics[f'P{peer} максимум буфера за интервал'].append(b * 1000 / 24)
                elif event == 'mix':
                    if f:
                        metrics[f'P{peer} ожидание начала микширования'].append(f)
                    if a:
                        metrics[f'P{peer} максимальная пауза микшера за интервал'].append(d)
                        metrics[f'P{peer} максимум обработки микшером за интервал'].append(e)
                elif event in ('filtered', 'error', 'state'):
                    totals[f'{event}:{detail}'] += 1
                elif event == 'log_drop':
                    totals['lost_records'] += a
    if not totals['end'] or totals['log_drop'] or totals['unreadable']:
        print('ВНИМАНИЕ: журнал не закрыт или есть пропуски записей.')
    if totals['mono_callback'] or totals['output:Mono']:
        print('ВНИМАНИЕ: Unity сообщает о монофоническом звуке. Проверьте режим вывода и устройство.')
    print('События:', dict(totals))
    for peer, counts in sorted(connections.items()):
        print(f'P{peer}:', dict(counts))
    for label, values in metrics.items():
        stats(label, values, unit='%' if label.endswith('% шкалы') else 'дБFS' if label.endswith('дБFS') else 'дБ' if label.endswith('дБ') else 'мс')
    return start, packets


def compare(sender, receiver, label):
    start_a, a = sender
    start_b, b = receiver
    if len(a) != 1 or len(b) != 1:
        print('Сверка доступна только при одном голосовом собеседнике в каждом журнале.')
        return
    tx = next(iter(a.values()))['tx']
    rx = next(iter(b.values()))['rx']
    if not tx:
        return
    sent = Counter(seq for seq, _ in tx)
    got = Counter(seq for seq, _ in rx)
    times = {seq: tick for seq, tick in tx if sent[seq] == 1 and got[seq] == 1}
    delta = (start_b - start_a).total_seconds() * 1e6
    delays = [delta + tick - times[seq] for seq, tick in rx if seq in times]
    print(f'{label}: отправлено {len(tx)}, совпадений по номеру {sum((sent & got).values())}, '
          f'без пары на приёме {sum((sent - got).values())}, лишних на приёме {sum((got - sent).values())}.')
    if delays:
        baseline = min(delays)
        stats('Разброс от минимального времени доставки (уникальные номера)', [x - baseline for x in delays])
    print('Расхождения могут возникать из-за границ записи. Разброс включает Update и дрейф часов.')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('first', type=Path)
    parser.add_argument('second', nargs='?', type=Path)
    args = parser.parse_args()
    first = read(args.first)
    if args.second:
        second = read(args.second)
        compare(first, second, 'A → B')
        compare(second, first, 'B → A')
