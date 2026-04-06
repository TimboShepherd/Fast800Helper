<template>
  <div class="nutrition-page">
    <h1>Nutrition Tracking</h1>

    <div class="filters">
      <input
        v-model="dateSelected"
        type="date"
        @change="loadNutritionData"
      />
    </div>

    <div v-if="isLoading" class="loading">Loading...</div>

    <div v-else-if="nutrition" class="nutrition-container">
      <div class="nutrition-grid">
        <div class="nutrition-card">
          <h3>Calories</h3>
          <div class="value">{{ Math.round(nutrition.calories) }}</div>
          <div class="progress-bar">
            <div class="progress" :style="{ width: getProgressPercentage(nutrition.calories) }"></div>
          </div>
        </div>

        <div class="nutrition-card">
          <h3>Protein</h3>
          <div class="value">{{ Math.round(nutrition.protein) }}<span class="unit">g</span></div>
          <div class="progress-bar">
            <div class="progress protein" :style="{ width: getProgressPercentage(nutrition.protein, 150) }"></div>
          </div>
        </div>

        <div class="nutrition-card">
          <h3>Carbohydrates</h3>
          <div class="value">{{ Math.round(nutrition.carbohydrates) }}<span class="unit">g</span></div>
          <div class="progress-bar">
            <div class="progress carbs" :style="{ width: getProgressPercentage(nutrition.carbohydrates, 200) }"></div>
          </div>
        </div>

        <div class="nutrition-card">
          <h3>Fat</h3>
          <div class="value">{{ Math.round(nutrition.fat) }}<span class="unit">g</span></div>
          <div class="progress-bar">
            <div class="progress fat" :style="{ width: getProgressPercentage(nutrition.fat, 65) }"></div>
          </div>
        </div>
      </div>
    </div>

    <div v-else class="no-data">
      No nutrition data for this date
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useAuthStore } from '../stores/authStore'
import apiClient from '../api/client'

const authStore = useAuthStore()

const today = new Date()
const dateSelected = ref(today.toISOString().split('T')[0])
const nutrition = ref<any>(null)
const isLoading = ref(false)

onMounted(() => {
  loadNutritionData()
})

const loadNutritionData = async () => {
  isLoading.value = true
  try {
    const response = await apiClient.get(`/nutrition/daily/${dateSelected.value}`, {
      params: { userId: authStore.userId }
    })
    nutrition.value = response.data
  } catch (error) {
    nutrition.value = null
  } finally {
    isLoading.value = false
  }
}

const getProgressPercentage = (value: number, target: number = 2000) => {
  return `${Math.min((value / target) * 100, 100)}%`
}
</script>

<style scoped>
.nutrition-page {
  padding: 2rem;
}

h1 {
  color: #2c3e50;
  margin-bottom: 2rem;
}

.filters {
  margin-bottom: 2rem;
}

input[type="date"] {
  padding: 0.75rem;
  border: 1px solid #ddd;
  border-radius: 5px;
  font-size: 1rem;
}

.nutrition-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 1.5rem;
}

.nutrition-card {
  background: white;
  padding: 1.5rem;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
}

.nutrition-card h3 {
  margin-top: 0;
  color: #2c3e50;
}

.value {
  font-size: 2.5rem;
  font-weight: bold;
  color: #667eea;
}

.unit {
  font-size: 1rem;
  color: #7f8c8d;
}

.progress-bar {
  width: 100%;
  height: 8px;
  background: #eee;
  border-radius: 4px;
  overflow: hidden;
  margin-top: 1rem;
}

.progress {
  height: 100%;
  background: linear-gradient(90deg, #667eea, #764ba2);
  border-radius: 4px;
  transition: width 0.3s ease;
}

.progress.protein {
  background: linear-gradient(90deg, #42a5f5, #1e88e5);
}

.progress.carbs {
  background: linear-gradient(90deg, #ef5350, #e53935);
}

.progress.fat {
  background: linear-gradient(90deg, #ffa726, #fb8c00);
}

.no-data {
  text-align: center;
  padding: 2rem;
  color: #7f8c8d;
  font-style: italic;
}

.loading {
  text-align: center;
  padding: 2rem;
  color: #667eea;
}
</style>
