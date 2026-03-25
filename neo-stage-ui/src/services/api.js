import axios from 'axios';

const apiClient = axios.create({
  baseURL: 'http://localhost:5172/api', // Vérifiez votre port .NET
  headers: { 'Content-Type': 'application/json' }
});

// Injecter le token automatiquement
apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

export default {
  // Authentification
  login(data) { return apiClient.post('/Auth/login', data); },
  googleLogin(data) { return apiClient.post('/Auth/google-login', data); },
  finaliserActivation(data) { return apiClient.post('/SuperAdmin/finaliser-activation', data); },

  // Campagnes
  getCampagnes() { return apiClient.get('/Campagnes'); },
  creerCampagne(data) { return apiClient.post('/Campagnes', data); },
  soumettreResultat(data) { return apiClient.post('/Campagnes/soumettre-resultat', data); },

  // Questions
  getQuestions() { return apiClient.get('/Questions'); },
  creerQuestion(data) { return apiClient.post('/Questions', data); },
  genererQuestionIA(sujet) { return apiClient.post('/Questions/generer-ia', { sujet }); },

  // Rapports
  getStatsGlobales() { return apiClient.get('/Rapports/stats-globales'); },
  getCandidatsScores() { return apiClient.get('/Rapports/candidats-scores'); },

  // SuperAdmin
  getPending() { return apiClient.get('/Admin/pending'); },
  approuverEntreprise(id) { return apiClient.post(`/Admin/approve/${id}`); },
  rejectRegistration(id, reason = "") { return apiClient.post(`/Admin/reject/${id}`, { reason }); },
  getSuperAdminStats() { return apiClient.get('/SuperAdmin/stats'); },
  getPlatformUsers() { return apiClient.get('/SuperAdmin/users'); },
  toggleUserStatus(id) { return apiClient.post(`/SuperAdmin/toggle-user/${id}`); },
  createOrganization(data) { return apiClient.post('/SuperAdmin/organizations', data); },
  getAuditLogs() { return apiClient.get('/SuperAdmin/audit-logs'); }
};

