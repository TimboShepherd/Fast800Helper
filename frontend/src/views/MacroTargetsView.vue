<template>
  <div class="macro-targets-page">
    <h1>Macro Targets</h1>

    <div class="new-target-form">
      <h3>Create New Target Period</h3>
      <div class="form-grid">
        <input v-model="newTarget.startDate" type="date" placeholder="Start Date" />
        <input v-model="newTarget.endDate" type="date" placeholder="End Date" />
        <input v-model.number="newTarget.dailyCalories" type="number" placeholder="Daily Calories" />
        <input v-model.number="newTarget.dailyProtein" type="number" placeholder="Daily Protein (g)" />
        <input v-model.number="newTarget.dailyCarbohydrates" type="number" placeholder="Daily Carbs (g)" />
        <input v-model.number="newTarget.dailyFat" type="number" placeholder="Daily Fat (g)" />
      </div>
      <button @click="addTarget" class="add-btn">Create Target</button>
    </div>

    <div v-if="isLoading" class="loading">Loading...</div>

    <div v-else class="targets-container">
      <h3>Current Targets</h3>
      <div v-if="targets.length === 0" class="no-targets">
        No macro targets set. Create one above to get started!
      </div>

      <div v-else class="targets-list">
        <div v-for="(target, index) in targets" :key="index" class="target-card">
          <div class="target-period">
            {{ formatDate(target.startDate) }} to {{ formatDate(target.endDate) }}
          </div>
          <div class="target-details">
            <div class="macro">
              <span class="label">Calories/day:</span>
              <span class="value">{{ Math.round(target.dailyCalories) }}</span>
            </div>
            <div class="macro">
              <span class="label">Protein/day:</span>
              <span class="value">{{ Math.round(target.dailyProtein) }}g</span>
            </div>
            <div class="macro">
              <span class="label">Carbs/day:</span>
              <span class="value">{{ Math.round(target.dailyCarbohydrates) }}g</span>
            </div>
            <div class="macro">
              <span class="label">Fat/day:</span>
              <span class="value">{{ Math.round(target.dailyFat) }}g</span>
            </div>
          </div>
          <button @click="deleteTarget(index)" class="delete-btn">Delete</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useAuthStore } from '../stores/authStore'
import apiClient from '../api/client'

const authStore = useAuthStore()

const newTarget = ref<{
  startDate: string
  endDate: string
  dailyCalories: number
  dailyProtein: number
  dailyCarbohydrates: number
  dailyFat: number
}>({
  startDate: new Date().toISOString().split('T')[0],
  endDate: new Date(Date.now() + 30 * 24 * 60 * 60 * 1000).toISOString().split('T')[0],
  dailyCalories: 2000,
  dailyProtein: 150,
  dailyCarbohydrates: 200,
  dailyFat: 65
})

const targets = ref<any[]>([])
const isLoading = ref(false)

onMounted(() => {
  loadTargets()
})

const loadTargets = async () => {
  isLoading.value = true
  try {
    const response = await apiClient.get('/macrotargets', {
      params: { userId: authStore.userId }
    })
    targets.value = response.data
  } catch (error) {
    console.error('Failed to load targets:', error)
  } finally {
    isLoading.value = false
  }
}

const addTarget = async () => {
  try {
    const response = await apiClient.post('/macrotargets', newTarget.value, {
      params: { userId: authStore.userId }
    })
    targets.value.push(response.data)
    newTarget.value = {
      startDate: new Date().toISOString().split('T')[0],
      endDate: new Date(Date.now() + 30 * 24 * 60 * 60 * 1000).toISOString().split('T')[0],
      dailyCalories: 2000,
      dailyProtein: 150,
      dailyCarbohydrates: 200,
      dailyFat: 65
    }
  } catch (error) {
    console.error('Failed to add target:', error)
  }
}

const deleteTarget = async (index: number) => {
  try {
    // Note: This is simplified; you'd need to get the actual ID from the target
    const targetId = targets.value[index].id
    await apiClient.delete(`/macrotargets/${targetId}`, {
      params: { userId: authStore.userId }
    })
    targets.value.splice(index, 1)
  } catch (error) {
    console.error('Failed to delete target:', error)
  }
}

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString()
}
</script>

<style scoped>
.macro-targets-page {
  padding: 2rem;
}

h1, h3 {
  color: #2c3e50;
}

.new-target-form {
  background: #f0f4ff;
  padding: 1.5rem;
  border-radius: 8px;
  margin-bottom: 2rem;
}

.form-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
  gap: 1rem;
  margin: 1rem 0;
}

input {
  padding: 0.75rem;
  border: 1px solid #ddd;
  border-radius: 5px;
  font-size: 0.9rem;
}

.add-btn {
  padding: 0.75rem 1.5rem;
  background-color: #667eea;
  color: white;
  border: none;
  border-radius: 5px;
  cursor: pointer;
  font-weight: 600;
  transition: background-color 0.3s;
}

.add-btn:hover {
  background-color: #5568d3;
}

.targets-list {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 1.5rem;
}

.target-card {
  background: white;
  padding: 1.5rem;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
  border-left: 4px solid #667eea;
}

.target-period {
  font-size: 0.9rem;
  color: #667eea;
  font-weight: 600;
  margin-bottom: 1rem;
  padding-bottom: 0.5rem;
  border-bottom: 1px solid #eee;
}

.target-details {
  margin-bottom: 1rem;
}

.macro {
  display: flex;
  justify-content: space-between;
  padding: 0.5rem 0;
  color: #2c3e50;
}

.label {
  font-weight: 500;
}

.value {
  color: #667eea;
  font-weight: 600;
}

.delete-btn {
  background: #e74c3c;
  color: white;
  padding: 0.5rem 1rem;
  border: none;
  border-radius: 5px;
  cursor: pointer;
  width: 100%;
  transition: background-color 0.3s;
}

.delete-btn:hover {
  background: #c0392b;
}

.no-targets {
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
