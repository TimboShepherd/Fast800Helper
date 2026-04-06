<template>
  <div id="app" class="app-container">
    <nav class="navbar">
      <div class="nav-brand">
        <h1>Fast 800 Helper</h1>
      </div>
      <ul class="nav-menu" v-if="authStore.isAuthenticated">
        <li><router-link to="/">Dashboard</router-link></li>
        <li><router-link to="/nutrition">Nutrition</router-link></li>
        <li><router-link to="/shopping">Shopping List</router-link></li>
        <li><router-link to="/targets">Macro Targets</router-link></li>
        <li><a href="#" @click="logout">Logout</a></li>
      </ul>
    </nav>

    <main class="main-content">
      <router-view />
    </main>
  </div>
</template>

<script setup lang="ts">
import { useAuthStore } from './stores/authStore'
import router from './router'

const authStore = useAuthStore()

const logout = async () => {
  authStore.logout()
  await router.push('/login')
}
</script>

<style scoped>
.app-container {
  min-height: 100vh;
  background-color: #f5f5f5;
}

.navbar {
  background-color: #2c3e50;
  color: white;
  padding: 1rem 2rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.nav-brand h1 {
  margin: 0;
  font-size: 1.5rem;
}

.nav-menu {
  list-style: none;
  display: flex;
  gap: 2rem;
  margin: 0;
  padding: 0;
}

.nav-menu a {
  color: white;
  text-decoration: none;
  transition: color 0.3s;
}

.nav-menu a:hover {
  color: #42b983;
}

.nav-menu a.router-link-active {
  color: #42b983;
  border-bottom: 2px solid #42b983;
}

.main-content {
  max-width: 1200px;
  margin: 2rem auto;
  padding: 0 1rem;
}
</style>
