# Factura de consumo electrico con igv
# Entrada
KWh = float(input("Ingrese la cantidad de KWh consumidos:"))
# Proceso
subtotal = 5 + (KWh*0.55)
igv = subtotal*0.18
total = subtotal + igv
# Salida
print(f"El consumo electrico total con IGV es: {total}")