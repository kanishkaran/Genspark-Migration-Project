

export interface ProductModel {
    productId: number;
    productName: string;
    image: string;
    price: number;
    user: string;
    category: string;
    color: string;
    model: string;
    sellStartDate: string;
    sellEndDate: string;
    isNew: number;
}


export interface AddProduct {
    productName: string;
    image?: File;
    price?: number;
    userId: number;
    categoryId: number;
    colorId: number;
    modelId: number;
    sellStartDate?: string | Date;
    sellEndDate?: string | Date;
}


export interface CartItem {
  productId: number;
  quantity: number;
}
