sueldo_fijo = float(input("ingrese el sueldo fijo: "))
venta1 = float(input("Ingrese el monto de la venta 1: "))
venta2 = float(input("Ingrese el monto de la venta 2: "))
venta3 = float(input("Ingrese el monto de la venta 3: "))

comision = (venta1 + venta2 + venta3) * 0.10
sueldo_final = sueldo_fijo + comision

print("comision:" , comision)
print("sueldo final:" , sueldo_final)