// API İngilizce sabit döner; ekranda Türkçesi gösterilir
export const STATUS = {
  New: 'Yeni',
  InProgress: 'Geliştiricide',
  ReadyForTest: 'Teste hazır',
  Reopened: 'Yeniden açıldı',
  Rejected: 'Reddedildi',
  Closed: 'Kapandı',
};

export const SEVERITY = { Low: 'Düşük', Medium: 'Orta', High: 'Yüksek', Critical: 'Kritik' };

export const ROLE = { TESTER: 'Test Uzmanı', DEVELOPER: 'Geliştirici', ADMIN: 'Yönetici' };

export const formatDate = (value) => new Date(value).toLocaleString('tr-TR');
