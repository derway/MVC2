// ES6: 模組化與解構
export const processUsers = async (users = []) => {
  // ES6: let/const、箭頭函式、模板字串
  const log = (msg) => console.log(`[UserProcessor] ${msg}`);

  // ES7: includes 判斷
  const hasAdmin = users.some(u => u.roles?.includes('admin'));

  // ES8: async/await + Object.entries
  const userMap = Object.fromEntries(
    users.map(u => [u.id, { ...u, isAdmin: u.roles?.includes('admin') }])
  );

  // ES9: Promise.finally
  return fetchUserStats()
    .then(stats => {
      // ES10: Object.fromEntries + flatMap
      const enriched = users.flatMap(u => {
        const stat = stats.find(s => s.id === u.id);
        return stat ? [{ ...u, stat }] : [];
      });

      // ES11: Optional chaining + Nullish Coalescing
      const summary = enriched.map(u => ({
        id: u.id,
        name: u.name ?? '未命名',
        score: u.stat?.score ?? 0,
        isAdmin: u.roles?.includes('admin') ?? false,
      }));

      log(`共處理 ${summary.length} 位使用者`);
      return summary;
    })
    .catch(err => {
      log(`錯誤：${err.message ?? '未知錯誤'}`);
      return [];
    })
    .finally(() => log(`hasAdmin: ${hasAdmin}`));
};

// 模擬 API 呼叫
async function fetchUserStats() {
  return new Promise((resolve) => {
    setTimeout(() => {
      resolve([
        { id: 1, score: 88 },
        { id: 2, score: 92 },
        { id: 3, score: 75 },
      ]);
    }, 300);
  });
}