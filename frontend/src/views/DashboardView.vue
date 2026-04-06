<template>
  <div class="dashboard">
    <h1>Dashboard</h1>

    <div class="welcome-section">
      <p>Welcome to your Fast 800 Helper dashboard!</p>
      <button @click="syncData" :disabled="isSyncing" class="sync-btn">
        {{ isSyncing ? 'Syncing...' : 'Sync Data' }}
      </button>
    </div>

    <div class="dashboard-grid">
      <div class="card">
        <h3>Today's Nutrition</h3>
        <div v-if="todayNutrition" class="nutrition-summary">
          <div class="stat">
            <span class="label">Calories</span>
            <span class="value">{{ Math.round(todayNutrition.calories) }}</span>
          </div>
          <div class="stat">
            <span class="label">Protein</span>
            <span class="value">{{ Math.round(todayNutrition.protein) }}g</span>
          </div>
          <div class="stat">
            <span class="label">Carbs</span>
            <span class="value">{{ Math.round(todayNutrition.carbohydrates) }}g</span>
          </div>
          <div class="stat">
            <span class="label">Fat</span>
            <span class="value">{{ Math.round(todayNutrition.fat) }}g</span>
          </div>
        </div>
        <p v-else class="no-data">No data available</p>
      </div>

      <div class="card">
        <h3>Active Targets</h3>
        <div v-if="activeTarget" class="target-summary">
          <div class="stat">
            <span class="label">Daily Calories Target</span>
            <span class="value">{{ Math.round(activeTarget.dailyCalories) }}</span>
          </div>
          <div class="stat">
            <span class="label">Protein Target</span>
            <span class="value">{{ Math.round(activeTarget.dailyProtein) }}g</span>
          </div>
        </div>
        <p v-else class="no-data">No active targets. <router-link to="/targets">Set targets</router-link></p>
      </div>

      <div class="card">
        <h3>Shopping List</h3>
        <div v-if="shoppingItems.length > 0">
          <p>{{ shoppingItems.length }} items pending</p>
          <router-link to="/shopping" class="view-link">View Shopping List →</router-link>
        </div>
        <p v-else class="no-data">Shopping list is empty</p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useAuthStore } from '../stores/authStore'
import apiClient from '../api/client'

const authStore = useAuthStore()

interface Nutrition {
  calories: number
  protein: number
  carbohydrates: number
  fat: number
}

interface MacroTarget {
  dailyCalories: number
  dailyProtein: number
  dailyCarbohydrates: number
  dailyFat: number
}

const todayNutrition = ref<Nutrition | null>(null)
const activeTarget = ref<MacroTarget | null>(null)
const shoppingItems = ref<any[]>([])
const isSyncing = ref(false)

onMounted(async () => {
  await loadDashboardData()
})

const loadDashboardData = async () => {
  try {
    const today = new Date().toISOString().split('T')[0]

    // Load today's nutrition
    const nutritionRes = await apiClient.get(`/nutrition/daily/${today}`, {
      params: { userId: authStore.userId }
    })
    todayNutrition.value = nutritionRes.data

    // Load active targets
    const targetRes = await apiClient.get('/macrotargets/active', {
      params: { userId: authStore.userId }
    })
    activeTarget.value = targetRes.data

    // Load shopping items
    const shoppingRes = await apiClient.get('/shoppinglist', {
      params: { userId: authStore.userId }
    })
    shoppingItems.value = shoppingRes.data
  } catch (error) {
    console.error('Failed to load dashboard data:', error)
  }
}

const syncData = async () => {
  isSyncing.value = true
  try {
    await apiClient.post('/nutrition/sync', {}, {
      params: { userId: authStore.userId },
      headers: { Authorization: `Bearer ${authStore.accessToken}` }
    })
    await loadDashboardData()
  } catch (error) {
    console.error('Sync failed:', error)
  } finally {
    isSyncing.value = false
  }
}
</script>

<style scoped>
.dashboard {
  padding: 2rem;
}

h1 {
  color: #2c3e50;
  margin-bottom: 2rem;
}

.welcome-section {
  background: #f0f4ff;
  padding: 1.5rem;
  border-radius: 8px;
  margin-bottom: 2rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.sync-btn {
  background-color: #667eea;
  color: white;
  border: none;
  padding: 0.75rem 1.5rem;
  border-radius: 5px;
  cursor: pointer;
  transition: background-color 0.3s;
}

.sync-btn:hover:not(:disabled) {
  background-color: #5568d3;
}

.sync-btn:disabled {
  opacity: 0.6;
}

.dashboard-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 2rem;
}

.card {
  background: white;
  padding: 1.5rem;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
}

.card h3 {
  margin-top: 0;
  color: #2c3e50;
  border-bottom: 2px solid #667eea;
  padding-bottom: 0.5rem;
}

.nutrition-summary, .target-summary {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 1rem;
}

.stat {
  display: flex;
  flex-direction: column;
  padding: 0.75rem;
  background: #f5f5f5;
  border-radius: 5px;
}

.stat .label {
  font-size: 0.85rem;
  color: #7f8c8d;
  font-weight: 500;
}

.stat .value {
  font-size: 1.5rem;
  color: #667eea;
  font-weight: 600;
  margin-top: 0.5rem;
}

.no-data {
  color: #7f8c8d;
  font-style: italic;
}

.view-link {
  color: #667eea;
  text-decoration: none;
  display: inline-block;
  margin-top: 0.5rem;
  transition: color 0.3s;
}

.view-link:hover {
  color: #5568d3;
}
</style>
