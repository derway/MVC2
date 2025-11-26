// apiHelper.js

const defaultHeaders = {
  'Content-Type': 'application/json',
  'X-Caller': 'frontend-ui',
};

function generateMetadata() {
  return {
    traceId: crypto.randomUUID?.() || Date.now().toString(),
    timestamp: new Date().toISOString(),
  };
}

async function apiFetch(url, options = {}) {
  const metadata = generateMetadata();
  const headers = {
    ...defaultHeaders,
    ...options.headers,
    'X-Trace-Id': metadata.traceId,
    'X-Timestamp': metadata.timestamp,
  };

  const config = {
    method: options.method || 'GET',
    headers,
    body: options.body ? JSON.stringify(options.body) : undefined,
    credentials: 'include', // 支援 cookie 傳遞
  };

  try {
    const response = await fetch(url, config);

    if (!response.ok) {
      const errorPayload = await response.json().catch(() => ({}));
      throw {
        status: response.status,
        traceId: metadata.traceId,
        message: errorPayload.message || 'API 錯誤',
        metadata,
      };
    }

    const data = await response.json();
    return { data, metadata };
  } catch (err) {
    console.error('API 錯誤:', err);
    // 可擴充 fallback 機制或 UI 回饋
    throw err;
  }
}