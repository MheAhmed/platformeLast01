<template>
  <div id="app">
    <router-view v-slot="{ Component }">
      <transition name="fade" mode="out-in">
        <component :is="Component" />
      </transition>
    </router-view>
  </div>
</template>

<style>
.fade-enter-active, .fade-leave-active { transition: opacity 0.2s ease; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
.fw-800 { font-weight: 800; }
.glass-card { background: white; border: 1px solid #f1f5f9; border-radius: 20px; transition: 0.3s; }
.glass-card:hover { transform: translateY(-5px); box-shadow: 0 10px 30px rgba(0,0,0,0.05); }
.icon-box-small { width: 40px; height: 40px; border-radius: 10px; display: flex; align-items: center; justify-content: center; }
.bg-indigo { background-color: #0f172a !important; }
.text-amber { color: #eab308 !important; }
.btn-amber { background-color: #eab308; color: #0f172a; border: none; }
.bg-success-soft { background-color: #dcfce7; }
</style>