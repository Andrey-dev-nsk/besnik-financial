import { createApp } from "vue";
import { createRouter, createWebHistory } from "vue-router";
import ui from "@nuxt/ui/vue-plugin";
import AdminPage from "./pages/AdminPage.vue";

import App from "./App.vue";
import HomePage from "./pages/HomePage.vue";
import ContactPage from "./pages/ContactPage.vue";
import AboutPage from "./components/AboutPage.vue";
import HowItWorksPage from "./components/HowItWorksPage.vue";
import "./style.css";

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: "/", component: HomePage },
    { path: "/about", component: AboutPage },
    { path: "/how-it-works", component: HowItWorksPage },
    { path: "/contact", component: ContactPage },
    { path: "/admin", component: AdminPage },
  ],
  scrollBehavior() {
    return { top: 0 };
  },
});

const app = createApp(App);

app.use(router);
app.use(ui);
app.mount("#app");
