<template>
  <!-- Ressources Système Premium -->
  <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css">
  <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/animate.css/4.1.1/animate.min.css">

  <div 
    class="premium-secure-viewport" 
    :class="{ 'lock-shield-active': securityBreach, 'exam-completed': quizFinished }"
    @contextmenu.prevent @copy.prevent @paste.prevent
  >
    <!-- FX LIGHT ARRIERE-PLAN (ÉPURÉ) -->
    <div class="pro-ambiance">
      <div class="light-orb orb-amber"></div>
      <div class="light-orb orb-indigo"></div>
      <div class="nano-grid"></div>
    </div>

    <!-- FILIGRANE DISCRET ANTI-TRAP -->
    <div class="security-stamp">
      <div v-for="n in 12" :key="n" class="stamp-line">
        NODE_AUTH: {{ sessionId }} // SYNC: {{ lastSyncLabel }} // CAND_ID: {{ candidateID }}
      </div>
    </div>

    <!-- 1. BARRE LATÉRALE IA (GUARDIAN) -->
    <aside class="proctor-aside" v-if="examStarted && !quizFinished">
      <div class="ai-unit">
        <div class="biometric-hud">
          <div class="scanner-bar"></div>
          <svg viewBox="0 0 200 200" class="proctor-svg">
            <rect x="55" y="50" width="90" height="85" rx="30" fill="white" stroke="#e2e8f0" stroke-width="2"/>
            <rect x="65" y="65" width="70" height="32" rx="16" fill="#0f172a" />
            <circle cx="85" cy="81" r="5" :fill="integrity < 50 ? '#ef4444' : '#ffb800'" />
            <circle cx="115" cy="81" r="5" :fill="integrity < 50 ? '#ef4444' : '#ffb800'" />
          </svg>
          <div class="ai-label">AI_SENSORS_ENABLED</div>
        </div>
      </div>

      <!-- Log stream sombe type Kernel -->
      <div class="log-stream-terminal mt-4">
        <div class="log-head"><i class="fa-solid fa-code me-2"></i>METRICS_SYNC</div>
        <div class="log-box" ref="logBox">
          <div v-for="(log, i) in securityLogs.slice(-10)" :key="i" class="log-entry">
            <span class="ts">[{{ log.time }}]</span> {{ log.msg }}
          </div>
        </div>
      </div>

      <div class="aside-footer mt-auto">
        <div class="sync-status mb-3">
          <i class="fa-solid fa-cloud-arrow-up text-amber"></i> Sync stable : {{ lastSyncLabel }}
        </div>
        <div class="integrity-report">
          <div class="d-flex justify-content-between mb-1">
             <label>CONFIANCE DATA</label>
             <span :class="integrity < 70 ? 'danger' : 'safe'">{{ integrity }}%</span>
          </div>
          <div class="i-track"><div class="i-fill" :style="{ width: integrity + '%' }"></div></div>
        </div>
      </div>
    </aside>

    <!-- 2. SCÈNE CENTRÉE -->
    <main class="main-terminal">
      
      <!-- NAV SUPERIEURE FLOTTANTE -->
      <header class="top-meta-nav" v-if="examStarted && !quizFinished">
        <div class="brand-shell">
          <div class="brand-square">E</div>
          <div class="brand-name">EVALUATECH <span>SECURE_LABS</span></div>
        </div>
        <div class="header-pills">
           <div class="timer-box-pro" :class="{ 'critical': secondsLeft < 60 }">
             <i class="fa-solid fa-clock-rotate-left"></i> {{ formatTime(secondsLeft) }}
           </div>
        </div>
      </header>

      <!-- SETUP CARD INITIAL -->
      <div v-if="!examStarted && !quizFinished" class="centering-layout">
        <div class="card-glass-setup animate__animated animate__zoomIn">
          <div class="icon-secure-ring mb-4">
             <i class="fa-solid fa-user-lock"></i>
          </div>
          <h1 class="title-display">Confinement du <span>Système</span></h1>
          <p class="subtitle-display">L'ouverture de l'examen impose une isolation complète de l'interface.</p>
          <div class="pro-checks my-5">
             <div class="c-req"><i class="fa-solid fa-display"></i> Détection multi-écran</div>
             <div class="c-req"><i class="fa-solid fa-keyboard"></i> Verrouillage clavier</div>
             <div class="c-req"><i class="fa-solid fa-cloud-sync"></i> Synchronisation persistent</div>
          </div>
          <button @click="initiateSession" class="btn-img btn-amber px-5">DEVERROUILLER L'ESPACE &rarr;</button>
        </div>
      </div>

      <!-- WORKSPACE QUESTIONNAIRE CENTRÉ -->
      <div v-if="examStarted && !quizFinished" class="centering-layout">
        <div class="exam-unit">
          <!-- Barre de progression Stepper -->
          <div class="pro-stepper mb-5">
             <div class="s-labels">SEQUENCE <span>{{ currentIndex + 1 }}</span> SUR {{ questions.length }}</div>
             <div class="s-track"><div class="s-fill" :style="{ width: ((currentIndex + 1) / questions.length * 100) + '%' }"></div></div>
          </div>

          <!-- LA CARTE DE QUESTION (FOCUS) -->
          <div class="surface-card-q animate__animated animate__fadeInUp">
            <div class="mod-badge">ISO_CERT // MODULE_CORE</div>
            <h2 class="h2-q">{{ questions[currentIndex].text }}</h2>

            <div class="options-pro-grid mt-5">
              <div 
                v-for="(option, idx) in questions[currentIndex].options" :key="idx"
                @click="pickOption(idx)"
                class="cyber-option-btn"
                :class="{ 'is-selected': answers[currentIndex] === idx }"
              >
                <div class="alpha-idx">{{ String.fromCharCode(65 + idx) }}</div>
                <div class="alpha-label">{{ option }}</div>
                <i v-if="answers[currentIndex] === idx" class="fa-solid fa-circle-check status-icon"></i>
              </div>
            </div>

            <!-- BOUTONS STYLE PHOTO : NAVIGATION -->
            <div class="footer-navigation mt-5 pt-4">
               <button @click="prev" class="btn-img btn-gray" :disabled="currentIndex === 0">&larr; PRÉCÉDENT</button>
               <button @click="next" class="btn-img btn-amber" :disabled="answers[currentIndex] === undefined">
                 {{ currentIndex === questions.length - 1 ? 'FINALISER L\'EXAMEN →' : 'VALIDER ET SUIVANT →' }}
               </button>
            </div>
          </div>
        </div>
      </div>

      <!-- ÉCRAN RÉSULTATS STYLE PHOTO REELLE -->
      <div v-else-if="quizFinished" class="centering-layout">
        <div class="card-glass-setup result-portal animate__animated animate__fadeInDown">
          <div class="medal-ico mb-3"><i class="fa-solid fa-certificate"></i></div>
          <h1 class="title-display">Validation du <span>Certificat</span></h1>
          
          <div class="visual-score my-5">
             <div class="val-score">{{ calculateScore() }}<span>/20</span></div>
             <div class="tag-credibility" :class="integrity < 70 ? 'danger' : 'success'">
                CRÉDIBILITÉ SESSION : {{ integrity }}%
             </div>
          </div>

          <!-- ACTIONS REELLES DE L'IMAGE -->
          <div class="photo-style-actions mt-5">
             <button @click="router.push('/dashboard')" class="btn-img btn-gray">&larr; Retour à l'accueil</button>
             
             <button @click="showCorrection = !showCorrection" class="btn-img btn-amber">
               Voir mes résultats &rarr;
             </button>

             <button @click="recommendAI" class="btn-img btn-indigo">Recommandations &rarr;</button>
          </div>

          <!-- MODULE DE CORRECTION AVANCÉ -->
          <transition name="fade">
            <div v-if="showCorrection" class="detailed-correction mt-5 text-start">
               <div v-for="(q, i) in questions" :key="i" class="correction-card mb-3" :class="answers[i] === q.correct ? 'is-valid' : 'is-wrong'">
                  <div class="d-flex justify-content-between align-items-center">
                    <span class="q-nb">Séquence {{ i + 1 }}</span>
                    <i :class="answers[i] === q.correct ? 'fa-solid fa-circle-check text-success' : 'fa-solid fa-circle-xmark text-danger'"></i>
                  </div>
                  <p class="small text-slate-800 fw-bold mt-2">{{ q.text }}</p>
                  <div class="comp-box mt-3 small" v-if="answers[i] !== q.correct">
                     <span class="text-danger">Vous : {{ q.options[answers[i]] }}</span><br>
                     <span class="text-success">Correct : {{ q.options[q.correct] }}</span>
                  </div>
                  <div class="ai-tip mt-2 opacity-75 small italic">Explication : {{ q.explication }}</div>
               </div>
            </div>
          </transition>
        </div>
      </div>
    </main>

    <!-- BLOQUEUR SECURITE HARDWARE -->
    <transition name="scale">
      <div v-if="securityBreach && examStarted" class="lockdown-curtain">
         <div class="card-shield animate__animated animate__shakeX">
            <i class="fa-solid fa-shield-virus fa-4x text-danger mb-4"></i>
            <h2 class="text-dark">SÉCURITÉ RÉSEAU INTERROMPUE</h2>
            <p class="text-muted">Fenetre non-prioritaire ou tentative d'interception détectée.</p>
            <div class="err-box my-4">> SIG:OUT_OF_HUD_BOUNDS // WARN_ID: {{ warningCount }}</div>
            <button @click="restoreConnection" class="btn-img btn-amber w-100">RESTITUER LA SESSION →</button>
         </div>
      </div>
    </transition>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { useRouter } from 'vue-router';

const router = useRouter();

// --- DATASET ---
const questions = [
  { 
    text: "En Clean Architecture, quel est le but principal des Use Cases ?", 
    options: ["Gérer l'interface utilisateur", "Coordonner les règles métier spécifiques", "Gérer les types de base de données", "Compiler le code"], 
    correct: 1,
    explication: "Les Use Cases contiennent la logique métier spécifique à l'application."
  },
  { 
    text: "Quel protocole est principalement utilisé pour les API Temps Réel (Bidirectionnel) ?", 
    options: ["HTTPS", "gRPC / WebSockets", "SMTP", "POP3"], 
    correct: 1,
    explication: "gRPC et les WebSockets permettent une communication en temps réel continue."
  },
  { 
    text: "L'indice de performance O(log n) représente quelle complexité ?", 
    options: ["Complexité constante", "Complexité linéaire", "Complexité logarithmique", "Complexité quadratique"], 
    correct: 2,
    explication: "C'est typique d'un algorithme comme la recherche binaire."
  }
];

// --- STATES ---
const examStarted = ref(false);
const quizFinished = ref(false);
const isFullscreen = ref(false);
const isFocused = ref(true);
const integrity = ref(100);
const warningCount = ref(0);
const securityLogs = ref([]);
const answers = ref([]);
const currentIndex = ref(0);
const secondsLeft = ref(2100);
const showCorrection = ref(false);

const candidateID = ref("ADMIN-UX-PRO");
const sessionId = ref(Math.random().toString(36).substr(2, 8).toUpperCase());
const lastSyncLabel = ref("--:--");
const virtualIp = ref("10.0.85." + Math.floor(Math.random()*254));

const securityBreach = computed(() => (!isFocused.value || !isFullscreen.value) && examStarted.value && !quizFinished.value);

// --- SYNC ENGINE (Persistance locale) ---
const syncSave = () => {
    const pData = {
        answers: answers.value,
        index: currentIndex.value,
        time: secondsLeft.value,
        integrity: integrity.value,
        session: sessionId.value
    };
    localStorage.setItem('evaluatech_live_sync', JSON.stringify(pData));
    lastSyncLabel.value = new Date().toLocaleTimeString('fr-FR', { hour:'2-digit', minute:'2-digit' });
    addLog(`SYNC: Cloud persistent indexé.`);
};

const addLog = (m) => {
    securityLogs.value.push({ time: new Date().toLocaleTimeString(), msg: m });
};

// --- SECURITY HANDLERS ---
const handleViolation = (reason) => {
    if (quizFinished.value) return;
    warningCount.value++;
    integrity.value = Math.max(0, integrity.value - 25);
    addLog(`ALERT: Conformité rompue (${reason})`);
    if(integrity.value < 20) forceExit();
};

const forceExit = () => { quizFinished.value = true; alert("ECHEC_SECURITÉ : Intégrité compromise."); };

const setupSandbox = () => {
    window.addEventListener('keydown', (e) => {
        const forbidden = ['f12', 'f5', 'p', 'u', 's', 'r'];
        if (forbidden.includes(e.key.toLowerCase()) || (e.ctrlKey && forbidden.includes(e.key.toLowerCase()))) {
            e.preventDefault(); addLog("BLOCK: Touche bannie interceptée.");
        }
    });
    document.addEventListener('mouseleave', () => { if (examStarted.value) { isFocused.value = false; handleViolation("CURSEUR_EXIT"); }});
};

const initiateSession = () => {
    const el = document.documentElement;
    if(el.requestFullscreen) {
        el.requestFullscreen().then(() => {
            examStarted.value = true; isFullscreen.value = true; setupSandbox();
            addLog("PROTOCOL: SANDBOX_V8_ACTIF");
        });
    }
};

const pickOption = (idx) => { answers.value[currentIndex.value] = idx; syncSave(); };
const next = () => { 
    if (currentIndex.value < questions.length - 1) { currentIndex.value++; syncSave(); } 
    else { quizFinished.value = true; if(document.exitFullscreen) document.exitFullscreen(); }
};
const prev = () => { if(currentIndex.value > 0) currentIndex.value--; };
const calculateScore = () => ((answers.value.reduce((acc,a,i) => a === questions[i].correct ? acc+1 : acc,0) / questions.length) * 20).toFixed(1);
const restoreConnection = () => { document.documentElement.requestFullscreen(); isFocused.value = true; addLog("SYS: RECOVERY_SUCCESS"); };
const formatTime = (s) => `${Math.floor(s/60)}:${(s%60).toString().padStart(2, '0')}`;
const recommendAI = () => alert("Rapport analytique IA transmis par e-mail.");

// --- MOUNTED PERSISTANCE ---
onMounted(() => {
    const saved = localStorage.getItem('evaluatech_live_sync');
    if (saved) {
        const d = JSON.parse(saved);
        answers.value = d.answers;
        currentIndex.value = d.index;
        integrity.value = d.integrity;
    }
    setInterval(() => { if(examStarted.value && !quizFinished.value && secondsLeft.value > 0) secondsLeft.value--; }, 1000);
    document.addEventListener('fullscreenchange', () => {
        isFullscreen.value = !!document.fullscreenElement;
        if (!isFullscreen.value && examStarted.value) handleBreach("FS_ESCAPE");
    });
    window.addEventListener('blur', () => { if (examStarted.value) handleViolation("WINDOW_ALT_TAB"); });
});
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;600;700;800&family=JetBrains+Mono:wght@500&display=swap');

/* --- NUCLEO-INTERFACE STYLES --- */
.premium-secure-viewport {
  font-family: 'Plus Jakarta Sans', sans-serif;
  height: 100vh; background: #f8fafc; display: flex; overflow: hidden; position: relative; user-select: none;
}

/* EFFECTS BACKGROUND EPURE */
.pro-ambiance { position: absolute; inset: 0; z-index: 1; pointer-events: none;}
.light-orb { position: absolute; border-radius: 50%; filter: blur(140px); opacity: 0.15; }
.orb-amber { width: 600px; height: 600px; background: #fbbf24; top: -10%; right: -5%; }
.orb-indigo { width: 400px; height: 400px; background: #6366f1; bottom: -5%; left: -5%; }
.nano-grid { position: absolute; inset: 0; background-image: radial-gradient(rgba(0,0,0,0.03) 0.5px, transparent 1px); background-size: 35px 35px; }

/* WATERMARK DYNAMIQUE */
.security-stamp { position: fixed; inset: 0; z-index: 999; pointer-events: none; opacity: 0.03; transform: rotate(-25deg);}
.stamp-line { font-family: 'JetBrains Mono'; font-size: 13px; font-weight: 800; color: #000; margin-bottom: 90px; white-space: nowrap;}

/* BARRE PROCTOR LATERALE */
.proctor-aside {
  width: 290px; background: rgba(255,255,255,0.7); backdrop-filter: blur(40px);
  border-right: 1.5px solid #e2e8f0; z-index: 100; display: flex; flex-direction: column; padding: 25px;
}
.ai-unit { text-align: center;}
.biometric-hud { background: #fff; padding: 25px; border-radius: 20px; border: 1.5px solid #f1f5f9; position: relative;}
.scanner-bar { position: absolute; top: 0; width: 100%; height: 2px; background: #eab308; opacity: 0.3; animation: scanning 3s infinite linear; }
@keyframes scanning { 0% {top: 15%} 50% {top: 85%} 100% {top: 15%} }
.ai-label { font-size: 9px; font-weight: 800; color: #10b981; margin-top: 15px; letter-spacing: 0.5px;}

.log-stream-terminal { flex-grow: 1; margin: 25px 0;}
.log-head { font-size: 10px; font-weight: 800; color: #94a3b8; border-bottom: 1.2px solid #f1f5f9; padding-bottom: 5px; margin-bottom: 8px;}
.log-box { height: 200px; background: #0c0e14; border-radius: 12px; padding: 12px; font-family: 'JetBrains Mono'; color: #22c55e; font-size: 10px; overflow: hidden;}
.log-entry { margin-bottom: 4px; white-space: nowrap; opacity: 0.7;} .log-entry .ts { color: #475569;}

.i-track { height: 4px; background: #f1f5f9; border-radius: 50px; overflow: hidden; margin-top: 5px;}
.i-fill { height: 100%; background: #0f172a; transition: 0.4s;}
.safe { color: #10b981;} .danger { color: #ef4444;}

/* ZONE CENTRALE FOCUS */
.main-terminal { flex: 1; z-index: 10; display: flex; flex-direction: column; position: relative; overflow-y: auto; }
.centering-layout { flex: 1; display: flex; align-items: center; justify-content: center; }

/* NAV FLOTTANTE */
.top-meta-nav { height: 75px; padding: 0 40px; display: flex; align-items: center; justify-content: space-between; background: rgba(255,255,255,0.4); border-bottom: 1.5px solid #f1f5f9; position: sticky; top: 0; z-index: 50;}
.brand-shell { display: flex; align-items: center; }
.brand-square { background: #0f172a; color: #fff; width: 34px; height: 34px; border-radius: 8px; display: flex; align-items: center; justify-content: center; font-weight: 900;}
.brand-name { margin-left: 12px; font-weight: 800; font-size: 17px; color: #0f172a; } .brand-name span { color: #ffb800;}
.timer-box-pro { background: #0f172a; color: #fff; font-family: 'JetBrains Mono'; padding: 8px 18px; border-radius: 10px; font-size: 20px; font-weight: 900; }
.timer-box-pro.critical { background: #ef4444; }

/* QUESTION FOCUS BLOCK (MILEU) */
.exam-unit { width: 100%; max-width: 820px; }
.s-fill { height: 100%; background: #0f172a; transition: 0.5s; }
.s-track { height: 4px; background: #f1f5f9; border-radius: 10px; overflow: hidden; margin-top: 8px; }
.s-labels { font-size: 12px; font-weight: 800; text-align: center; color: #94a3b8;} .s-labels span { color: #0f172a; font-size: 18px; margin-right: 5px; }

.surface-card-q { background: #fff; padding: 50px; border-radius: 35px; box-shadow: 0 15px 40px -20px rgba(0,0,0,0.05); border: 1.5px solid #f1f5f9;}
.mod-badge { font-size: 10px; font-weight: 800; color: #eab308; letter-spacing: 2px; border-left: 3.5px solid #ffb800; padding-left: 15px; margin-bottom: 30px;}
.h2-q { font-size: 26px; font-weight: 800; color: #0f172a; line-height: 1.4; margin-bottom: 45px;}

.cyber-option-btn {
    display: flex; align-items: center; padding: 18px 25px; background: #f8fafc; border: 1.2px solid #f1f5f9;
    border-radius: 18px; margin-bottom: 12px; cursor: pointer; transition: 0.2s cubic-bezier(0.4, 0, 0.2, 1);
}
.cyber-option-btn:hover { border-color: #94a3b8; transform: translateX(8px);}
.cyber-option-btn.is-selected { background: #0f172a; border-color: #0f172a; color: #fff;}

.alpha-idx { width: 38px; height: 38px; background: #fff; border-radius: 8px; display: flex; align-items: center; justify-content: center; font-weight: 900; margin-right: 20px; border: 1px solid #f1f5f9; color: #0f172a;}
.alpha-label { font-weight: 700; flex-grow: 1; }
.status-icon { color: #ffb800; font-size: 20px;}

/* BOUTONS PHOTO PRO RÉEL */
.photo-style-actions { display: flex; justify-content: center; gap: 14px; }
.btn-img {
    padding: 13px 26px; border-radius: 12px; font-weight: 700; font-size: 15px; border: none; cursor: pointer; transition: 0.25s; 
    display: flex; align-items: center; gap: 8px;
}
.btn-gray { background: #e2e8f0; color: #1e293b; }
.btn-amber { background: #ffb800; color: #fff; box-shadow: 0 10px 25px -10px rgba(255, 184, 0, 0.5); }
.btn-indigo { background: #5d45ff; color: #fff; }
.btn-img:hover:not(:disabled) { transform: translateY(-4px); filter: brightness(1.05); }

/* ÉCRAN RÉSULTATS */
.val-score { font-size: 110px; font-weight: 900; color: #0f172a; line-height: 1; } .val-score span { font-size: 30px; color: #cbd5e1;}
.tag-credibility { padding: 6px 18px; border-radius: 50px; font-weight: 800; font-size: 11px; margin-top: 15px; display: inline-block; }
.tag-credibility.success { background: #dcfce7; color: #15803d; } .tag-credibility.danger { background: #fee2e2; color: #ef4444; }

/* MODULE CORRECTION DETAIL */
.detailed-correction { background: #fcfcfd; border-radius: 20px; border: 1.5px solid #f1f5f9; padding: 25px; max-height: 350px; overflow-y: auto; width: 100%;}
.correction-card { background: #fff; padding: 15px; border-radius: 16px; border: 1.2px solid #f1f5f9; border-left-width: 5px;}
.is-valid { border-left-color: #22c55e; } .is-wrong { border-left-color: #ef4444; }
.correction-title { font-weight: 800; color: #94a3b8; font-size: 12px; margin-bottom: 15px; letter-spacing: 1px;}

/* SECURITY MODAL */
.lockdown-curtain { position: fixed; inset: 0; background: rgba(255,255,255,0.96); z-index: 5000; backdrop-filter: blur(15px); display: flex; align-items: center; justify-content: center;}
.card-shield { width: 480px; background: white; padding: 55px; border-radius: 40px; text-align: center; border: 1.5px solid #f1f5f9; box-shadow: 0 40px 100px -20px rgba(0,0,0,0.1);}
</style>