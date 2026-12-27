import { useEffect, useRef } from 'react';
import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import { API_URL } from './axiosClient';

// SignalR bağlantısı. bugId verilirse o hatanın odasına katılır.
// onSync: bağlanınca ve yeniden bağlanınca çağrılır (arada kaçan olaylar için)
export function useBugHub({ bugId, events, onSync }) {
  const latest = useRef({ events, onSync });
  useEffect(() => {
    latest.current = { events, onSync };
  });
  const names = Object.keys(events).join(',');

  useEffect(() => {
    const connection = new HubConnectionBuilder()
      .withUrl(`${API_URL}/hubs/bugs`, { accessTokenFactory: () => localStorage.getItem('token') })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();

    names.split(',').forEach((name) => connection.on(name, (data) => latest.current.events[name]?.(data)));

    let stopped = false;
    const join = async () => {
      if (bugId) await connection.invoke('JoinBug', bugId); // Yeniden bağlanınca odaya tekrar girilir
      latest.current.onSync?.();
    };
    connection.onreconnected(join);

    const started = connection
      .start()
      .then(() => (stopped ? null : join()))
      .catch((err) => !stopped && console.error('Canlı bağlantı kurulamadı:', err));

    return () => {
      stopped = true;
      started.finally(() => connection.stop());
    };
  }, [bugId, names]);
}
