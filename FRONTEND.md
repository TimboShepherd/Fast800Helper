# Frontend Development Guide

## Project Structure

```
frontend/
├── src/
│   ├── main.ts                 # App entry point
│   ├── App.vue                 # Root component
│   ├── api/
│   │   └── client.ts           # Axios configuration
│   ├── router/
│   │   └── index.ts            # Vue Router setup
│   ├── stores/
│   │   └── authStore.ts        # Pinia auth store
│   ├── views/
│   │   ├── LoginView.vue
│   │   ├── DashboardView.vue
│   │   ├── NutritionView.vue
│   │   ├── ShoppingListView.vue
│   │   └── MacroTargetsView.vue
│   └── types/                  # TypeScript interfaces (if needed)
├── vite.config.ts              # Vite configuration
├── tsconfig.json               # TypeScript configuration
└── package.json
```

## Development Workflow

### Starting Development Server
```bash
cd frontend
npm install  # First time only
npm run dev
```

The frontend will be available at `http://localhost:5173` with hot module replacement.

### Building for Production
```bash
npm run build
```

Output is placed in `src/Fast800Helper.API/wwwroot` for backend to serve.

## Component Creation

### Creating a New View Component

1. **Create Vue file** in `src/views/`:
```vue
<template>
  <div class="my-view">
    <h1>{{ title }}</h1>
    <p>{{ message }}</p>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'

const title = ref('My View')
const message = ref('Hello World')
</script>

<style scoped>
.my-view {
  padding: 2rem;
}

h1 {
  color: #2c3e50;
}
</style>
```

2. **Add route** in `src/router/index.ts`:
```typescript
{
  path: '/myview',
  name: 'MyView',
  component: () => import('../views/MyView.vue'),
  meta: { requiresAuth: true }  // Optional: require authentication
}
```

3. **Add navigation link** in `App.vue`:
```vue
<router-link to="/myview">My View</router-link>
```

### Using the Composition API

```vue
<template>
  <div>
    <p>Count: {{ count }}</p>
    <button @click="increment">Increment</button>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'

// Reactive state
const count = ref(0)

// Computed property
const doubled = computed(() => count.value * 2)

// Method
const increment = () => {
  count.value++
}
</script>
```

## State Management with Pinia

### Creating a Store

1. **Create store file** in `src/stores/`:
```typescript
import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

export const useMyStore = defineStore('myStore', () => {
  // State
  const items = ref<string[]>([])
  const selectedItem = ref<string | null>(null)
  
  // Computed
  const itemCount = computed(() => items.value.length)
  
  // Actions
  const addItem = (item: string) => {
    items.value.push(item)
  }
  
  const removeItem = (item: string) => {
    items.value = items.value.filter(i => i !== item)
  }
  
  return {
    items,
    selectedItem,
    itemCount,
    addItem,
    removeItem
  }
})
```

2. **Use in component**:
```vue
<script setup lang="ts">
import { useMyStore } from '@/stores/myStore'

const store = useMyStore()

// Access state
console.log(store.items)
console.log(store.itemCount)

// Call actions
store.addItem('New Item')
</script>
```

## API Communication

### Making API Calls

```typescript
import apiClient from '@/api/client'

// GET request
const data = await apiClient.get('/endpoint', {
  params: { userId: 123 }
})

// POST request
const response = await apiClient.post('/endpoint', {
  name: 'value'
}, {
  params: { userId: 123 }
})

// PUT request
await apiClient.put('/endpoint/123', {
  name: 'updated'
})

// DELETE request
await apiClient.delete('/endpoint/123')
```

### Creating an API Service Module

```typescript
// src/api/services/nutritionService.ts
import apiClient from '../client'

export const nutritionService = {
  getDailyNutrition: (userId: number, date: string) =>
    apiClient.get(`/nutrition/daily/${date}`, { params: { userId } }),
  
  getMacroProgress: (userId: number, startDate: string, endDate: string) =>
    apiClient.get('/nutrition/progress', {
      params: { userId, startDate, endDate }
    }),
  
  syncData: (userId: number) =>
    apiClient.post('/nutrition/sync', {}, {
      params: { userId }
    })
}
```

Use in components:
```typescript
import { nutritionService } from '@/api/services/nutritionService'

const nutrition = await nutritionService.getDailyNutrition(123, '2024-01-01')
```

## Handling Authentication

### Using Auth Store

```typescript
import { useAuthStore } from '@/stores/authStore'

const authStore = useAuthStore()

// Login
await authStore.login(email, password)

// Check if authenticated
if (authStore.isAuthenticated) {
  // User is logged in
}

// Get access token (usually handled automatically)
const token = authStore.accessToken

// Logout
await authStore.logout()
```

### Protecting Routes

Already configured in `router/index.ts`:
```typescript
router.beforeEach((to, from, next) => {
  const authStore = useAuthStore()
  
  if (to.meta.requiresAuth && !authStore.isAuthenticated) {
    next('/login')
  } else {
    next()
  }
})
```

Mark routes that require auth:
```typescript
{
  path: '/protected',
  component: () => import('../views/ProtectedView.vue'),
  meta: { requiresAuth: true }  // ← This triggers the guard
}
```

## Forms and Validation

### Basic Form with Validation

```vue
<template>
  <form @submit.prevent="submitForm">
    <input v-model="form.name" required />
    <input v-model.number="form.quantity" type="number" required />
    <button type="submit" :disabled="!isFormValid">Submit</button>
    <div v-if="error" class="error">{{ error }}</div>
  </form>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'

const form = ref({
  name: '',
  quantity: 1
})

const error = ref('')

const isFormValid = computed(() => {
  return form.value.name.trim() !== '' && form.value.quantity > 0
})

const submitForm = async () => {
  if (!isFormValid.value) return
  
  try {
    // Submit to API
    error.value = ''
  } catch (err: any) {
    error.value = err.message
  }
}
</script>
```

## Styling Best Practices

### CSS Scoping
```vue
<style scoped>
/* These styles only apply to this component */
.message {
  color: red;
}
</style>
```

### Using CSS Variables for Theming
```vue
<style scoped>
:root {
  --primary-color: #667eea;
  --danger-color: #e74c3c;
}

.button {
  background-color: var(--primary-color);
}

.button.danger {
  background-color: var(--danger-color);
}
</style>
```

## Reactive Data Patterns

### One-Way Binding (Recommended)
```vue
<template>
  <input :value="count" @input="count = $event.target.value" />
  <!-- or -->
  <input :value="count" @input="updateCount" />
</template>

<script setup lang="ts">
const count = ref('')

const updateCount = (event: Event) => {
  count.value = (event.target as HTMLInputElement).value
}
</script>
```

### Two-Way Binding (v-model)
```vue
<template>
  <input v-model="count" />
  <!-- Shorthand for :value + @input -->
</template>
```

### Modifiers
```vue
<input v-model.number="quantity" />    <!-- Auto-convert to number -->
<input v-model.trim="name" />           <!-- Auto-trim whitespace -->
<input v-model.lazy="email" />          <!-- Only update on change -->
<form @submit.prevent="submit">         <!-- Prevent default -->
  <button @click.once="loadOnce">       <!-- Only once -->
</form>
```

## Common Patterns

### Loading State
```vue
<template>
  <div v-if="isLoading" class="loading">Loading...</div>
  <div v-else-if="error" class="error">{{ error }}</div>
  <div v-else>{{ data }}</div>
</template>

<script setup lang="ts">
const isLoading = ref(false)
const error = ref('')
const data = ref(null)

const loadData = async () => {
  isLoading.value = true
  error.value = ''
  
  try {
    data.value = await apiClient.get('/data')
  } catch (err: any) {
    error.value = err.message
  } finally {
    isLoading.value = false
  }
}
</script>
```

### Conditional Rendering
```vue
<template>
  <div v-if="user">{{ user.name }}</div>
  <div v-else-if="isLoading">Loading...</div>
  <div v-else>No user</div>
  
  <!-- Show/hide without removing from DOM -->
  <div v-show="isVisible">Visible when true</div>
</template>
```

### List Rendering
```vue
<template>
  <ul>
    <li v-for="item in items" :key="item.id">
      {{ item.name }}
      <button @click="deleteItem(item.id)">Delete</button>
    </li>
  </ul>
</template>

<script setup lang="ts">
const items = ref([
  { id: 1, name: 'Item 1' },
  { id: 2, name: 'Item 2' }
])

const deleteItem = (id: number) => {
  items.value = items.value.filter(item => item.id !== id)
}
</script>
```

## Performance Optimization

### Code Splitting/Lazy Loading
```typescript
// In router
component: () => import('../views/MyView.vue')  // Loaded only when route is accessed
```

### Memoization with Computed
```typescript
const expensiveResult = computed(() => {
  // This is only recalculated when dependencies change
  return complexCalculation(baseValue.value)
})
```

### Avoiding Unnecessary Re-renders
```typescript
// Good: Only update when needed
const handleClick = () => {
  if (mustUpdate) {
    state.value = newValue
  }
}

// Bad: Updates every parent render
<Child @event="() => state.value = newValue" />
```

## Debugging

### Vue DevTools
Install [Vue DevTools Browser Extension](https://devtools.vuejs.org/)
- Inspect component hierarchy
- Watch reactive state changes
- Time-travel debugging

### Console Debugging
```typescript
// Log reactive state
console.log(count.value)

// Watch for changes
watch(() => count.value, (newVal, oldVal) => {
  console.log(`Count changed from ${oldVal} to ${newVal}`)
})
```

### Network Debugging
- Open browser DevTools (F12)
- Go to Network tab
- Inspect API requests and responses
- Check headers and response status

## TypeScript Tips

### Component Props with TypeScript
```vue
<script setup lang="ts">
interface Props {
  modelValue: string
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  disabled: false
})

const emit = defineEmits<{
  'update:modelValue': [value: string]
}>()
</script>
```

### Async Functions
```typescript
const loadData = async (): Promise<void> => {
  try {
    const result: MyData = await apiClient.get('/endpoint')
    data.value = result
  } catch (err: unknown) {
    const error = err as AxiosError
    error.value = error.message
  }
}
```

## Testing Vue Components

```typescript
import { describe, it, expect, beforeEach } from 'vitest'
import { mount } from '@vue/test-utils'
import MyComponent from '@/components/MyComponent.vue'

describe('MyComponent', () => {
  let wrapper

  beforeEach(() => {
    wrapper = mount(MyComponent)
  })

  it('renders properly', () => {
    expect(wrapper.text()).toContain('Expected text')
  })

  it('handles user interaction', async () => {
    await wrapper.find('button').trigger('click')
    expect(wrapper.vm.count).toBe(1)
  })
})
```

## Useful Links

- [Vue 3 Documentation](https://vuejs.org/)
- [Vite Documentation](https://vitejs.dev/)
- [Pinia Documentation](https://pinia.vuejs.org/)
- [Vue Router Documentation](https://router.vuejs.org/)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/)
