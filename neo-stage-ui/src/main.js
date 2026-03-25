import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import { createPinia } from 'pinia'
import Toast from "vue-toastification"
import "vue-toastification/dist/index.css"


import vue3GoogleLogin from 'vue3-google-login' 

const app = createApp(App)

app.use(createPinia())
app.use(router)
app.use(Toast)


app.use(vue3GoogleLogin, {
  clientId: '387387561163-i1qqrq1mtuqrmkj3vl978ed9j4o392bk.apps.googleusercontent.com'
})

app.mount('#app')