

export interface LoginRequest {
    userName: string
    password: string
}

export interface LoginResponse {
    userId: number
    userName: string
    role: string
    accessToken: string
    refreshToken: string
}

export interface RegisterUser{
    userName: string
    role: string
    password: string
    isAdmin: boolean
    adminSecret?: string 
}