<template>
  <div class="shopping-list-page">
    <h1>Shopping List</h1>

    <div class="add-item-form">
      <input
        v-model="newItem.name"
        placeholder="Item name"
        @keyup.enter="addItem"
      />
      <input
        v-model.number="newItem.quantity"
        type="number"
        placeholder="Quantity"
        min="1"
      />
      <input
        v-model="newItem.unit"
        placeholder="Unit (e.g., kg, lbs, pieces)"
      />
      <button @click="addItem">Add Item</button>
    </div>

    <div v-if="isLoading" class="loading">Loading...</div>

    <div v-else class="items-list">
      <div v-if="items.length === 0" class="no-items">
        Shopping list is empty. Add items to get started!
      </div>

      <ul v-else>
        <li v-for="item in items" :key="item.id" :class="{ completed: item.isChecked }">
          <input
            type="checkbox"
            v-model="item.isChecked"
            @change="updateItem(item)"
          />
          <span class="item-name">{{ item.name }}</span>
          <span class="item-details">{{ item.quantity }} {{ item.unit }}</span>
          <button @click="deleteItem(item.id)" class="delete-btn">×</button>
        </li>
      </ul>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useAuthStore } from '../stores/authStore'
import apiClient from '../api/client'

const authStore = useAuthStore()

const newItem = ref<{ name: string; quantity: number; unit: string }>({
  name: '',
  quantity: 1,
  unit: 'pieces'
})

const items = ref<any[]>([])
const isLoading = ref(false)

onMounted(() => {
  loadShoppingList()
})

const loadShoppingList = async () => {
  isLoading.value = true
  try {
    const response = await apiClient.get('/shoppinglist', {
      params: { userId: authStore.userId }
    })
    items.value = response.data
  } catch (error) {
    console.error('Failed to load shopping list:', error)
  } finally {
    isLoading.value = false
  }
}

const addItem = async () => {
  if (!newItem.value.name.trim()) return

  try {
    const response = await apiClient.post('/shoppinglist', newItem.value, {
      params: { userId: authStore.userId }
    })
    items.value.push(response.data)
    newItem.value = { name: '', quantity: 1, unit: 'pieces' }
  } catch (error) {
    console.error('Failed to add item:', error)
  }
}

const updateItem = async (item: any) => {
  try {
    await apiClient.put(`/shoppinglist/${item.id}`, item, {
      params: { userId: authStore.userId }
    })
  } catch (error) {
    console.error('Failed to update item:', error)
  }
}

const deleteItem = async (itemId: number) => {
  try {
    await apiClient.delete(`/shoppinglist/${itemId}`, {
      params: { userId: authStore.userId }
    })
    items.value = items.value.filter(it => it.id !== itemId)
  } catch (error) {
    console.error('Failed to delete item:', error)
  }
}
</script>

<style scoped>
.shopping-list-page {
  padding: 2rem;
}

h1 {
  color: #2c3e50;
  margin-bottom: 2rem;
}

.add-item-form {
  display: flex;
  gap: 1rem;
  margin-bottom: 2rem;
  flex-wrap: wrap;
}

input {
  padding: 0.75rem;
  border: 1px solid #ddd;
  border-radius: 5px;
  font-size: 1rem;
  flex: 1;
  min-width: 150px;
}

button {
  padding: 0.75rem 1.5rem;
  background-color: #667eea;
  color: white;
  border: none;
  border-radius: 5px;
  cursor: pointer;
  font-weight: 600;
  transition: background-color 0.3s;
}

button:hover {
  background-color: #5568d3;
}

.items-list ul {
  list-style: none;
  padding: 0;
}

.items-list li {
  display: flex;
  align-items: center;
  background: white;
  padding: 1rem;
  margin-bottom: 0.5rem;
  border-radius: 5px;
  border-left: 4px solid #667eea;
  transition: opacity 0.3s;
}

.items-list li.completed {
  opacity: 0.6;
}

.items-list li.completed .item-name {
  text-decoration: line-through;
  color: #999;
}

.items-list input[type="checkbox"] {
  width: 20px;
  height: 20px;
  margin-right: 1rem;
  cursor: pointer;
  flex: 0 0 auto;
}

.item-name {
  flex: 1;
  font-weight: 500;
  color: #2c3e50;
}

.item-details {
  color: #7f8c8d;
  margin: 0 1rem;
  min-width: 100px;
}

.delete-btn {
  background: #e74c3c;
  padding: 0.25rem 0.75rem;
  font-size: 1.5rem;
  line-height: 1;
}

.delete-btn:hover {
  background: #c0392b;
}

.no-items {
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
