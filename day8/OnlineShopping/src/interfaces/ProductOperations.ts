
import { Product } from "../models/Product";

export interface ProductOperations {
    addProduct(product: Product): void;
    updateProduct(product: Product): void;
    deleteProduct(productId: number): void;
}
