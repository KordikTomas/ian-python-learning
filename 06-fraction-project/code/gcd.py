def gcd(num1, num2):
    if num2 > num1:
        num1, num2 = num2, num1

    if num2 == 0:
        raise ValueError("num2 je nula")

    zbytek = -1
    while zbytek != 0:
        zbytek = num1 % num2
        num1, num2 = num2, zbytek 

    return num1

result = gcd(800, 20)
print(result)
