import {useCallback, useEffect, useRef, useState} from 'react';

// Hook dùng chung để tải dữ liệu, giữ loading/error và cung cấp reload.
// Số generation bỏ qua kết quả request cũ khi đã có lần tải mới hoặc component bị gỡ.
export function useGatewayResource<T>(loader: () => Promise<T>, fallback: T) {
  const [data, setData] = useState<T>(fallback);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<unknown>();
  const generation = useRef(0);
  const reload = useCallback(async () => {
    // Đánh số lần tải để response cũ không ghi đè dữ liệu của lần tải mới hơn.
    const request = ++generation.current;
    setLoading(true);
    try {
      const result = await loader();
      if (request !== generation.current) return;
      setData(result); setError(undefined);
    } catch (reason) {if (request === generation.current) setError(reason);}
    finally {if (request === generation.current) setLoading(false);}
  }, [loader]);
  useEffect(() => {void reload();return () => {generation.current++;};}, [reload]);
  return {data, loading, error, reload, setData};
}
