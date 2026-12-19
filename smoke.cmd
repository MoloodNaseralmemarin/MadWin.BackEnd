@echo off
chcp 65001 >nul
echo === Final smoke test ===
curl -s -k --max-time 15 -o nul -w "menu HTTP=%%{http_code}\n" "https://localhost:7080/api/categories/menu"
curl -s -k --max-time 15 -o nul -w "products HTTP=%%{http_code}\n" "https://localhost:7080/api/products"
curl -s -k --max-time 15 -o nul -w "admin HTTP=%%{http_code}\n" "https://localhost:7080/api/products/admin"
curl -s -k --max-time 15 -o nul -w "brands HTTP=%%{http_code}\n" "https://localhost:7080/api/brands"
curl -s -k --max-time 15 -o nul -w "colors HTTP=%%{http_code}\n" "https://localhost:7080/api/colors"
curl -s -k --max-time 15 -o nul -w "discounted HTTP=%%{http_code}\n" "https://localhost:7080/api/products/discounted"
curl -s -k --max-time 15 -o nul -w "health HTTP=%%{http_code}\n" "https://localhost:7080/health"
curl -s -k --max-time 15 -o nul -w "scalar HTTP=%%{http_code}\n" "https://localhost:7080/scalar/v1"
echo EXIT=0
