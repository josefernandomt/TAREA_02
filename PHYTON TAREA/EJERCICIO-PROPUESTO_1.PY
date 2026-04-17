# Alquiler de una casa
# Entrada
habitaciones = int(input("Ingrese el numero de habitaciones:"))
baños = int(input("Ingrese el numero de baños:"))
patios = int(input("Ingrese la cantidad de patios:"))
# Proceso
pago_f = (habitaciones*30) + (baños*10) + (patios*15)
# Salida
print(f"El pago final por el alquiler de una casa es: {pago_f}")
