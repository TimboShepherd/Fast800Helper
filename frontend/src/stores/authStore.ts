import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import axios from 'axios'

export const useAuthStore = defineStore('auth', () => {
  const accessToken = ref<string | null>(localStorage.getItem('accessToken'))
  const refreshToken = ref<string | null>(localStorage.getItem('refreshToken'))
  const userId = ref<number | null>(parseInt(localStorage.getItem('userId') || '0') || null)

  const isAuthenticated = computed(() => !!accessToken.value)

  const login = async (email: string, password: string) => {
    const response = await axios.post('/api/authentication/login', { email, password })
    const { accessToken: token, refreshToken: refresh, expiresAt } = response.data

    accessToken.value = token
    refreshToken.value = refresh
    localStorage.setItem('accessToken', token)
    localStorage.setItem('refreshToken', refresh || '')

    // Set up auto-refresh before expiration
    setupTokenRefresh(expiresAt)
  }

  const refreshAccessToken = async () => {
    if (!refreshToken.value) return

    const response = await axios.post('/api/authentication/refresh', {
      refreshToken: refreshToken.value
    })

    const { accessToken: token, expiresAt } = response.data
    accessToken.value = token
    localStorage.setItem('accessToken', token)

    setupTokenRefresh(expiresAt)
  }

  const logout = async () => {
    if (accessToken.value) {
      try {
        await axios.post('/api/authentication/logout',
          { accessToken: accessToken.value },
          { headers: { Authorization: `Bearer ${accessToken.value}` } }
        )
      } catch (error) {
        console.error('Logout error:', error)
      }
    }

    accessToken.value = null
    refreshToken.value = null
    userId.value = null
    localStorage.removeItem('accessToken')
    localStorage.removeItem('refreshToken')
    localStorage.removeItem('userId')
  }

  const setupTokenRefresh = (expiresAt: string) => {
    const expirationTime = new Date(expiresAt).getTime()
    const now = Date.now()
    const timeUntilExpire = expirationTime - now
    const refreshBefore = 5 * 60 * 1000 // Refresh 5 minutes before expiry

    setTimeout(() => {
      refreshAccessToken()
    }, Math.max(timeUntilExpire - refreshBefore, 1000))
  }

  return {
    accessToken,
    refreshToken,
    userId,
    isAuthenticated,
    login,
    logout,
    refreshAccessToken
  }
})
