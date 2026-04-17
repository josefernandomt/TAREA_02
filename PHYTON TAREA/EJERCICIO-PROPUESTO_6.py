habitaciones = int(input("ingrese cantidad de habitaciones: "))
banos = int(input("ingrese cantidad de baños: "))
patios = int(input("ingrese cantidad de patios: "))

pago_total = (habitaciones * 30) + (baños * 10) + (patios * 15)

print("pago total:" ,pago_total)