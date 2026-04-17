sueldo_fijo = float(input("Ingrese el sueldo fijo:"))
venta1 = float(input("Ingrese el monto de la venta 1:"))
venta2 = float(input("Ingrese el monto de la venta 2:"))
venta3 = float(input("Ingrese el monto de la venta 3:"))
comision = (venta1 + venta2 + venta3)*0.10
sueldo_final = sueldo_fijo + comision 
print(f"La comision obtenida por las 2 primeras ventas es: {comision}")
print(f"El sueldo final es: {sueldo_final}")