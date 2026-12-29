def gcd(a, b):
    if a > b:
        a, b = b,a

    if b == 0:
        raise ValueError("b je nula")

    zbytek = -1
    while zbytek != 0:
        zbytek = a % b
        a,b  =  b,zbytek 

    return a

result = gcd(4, 6)
print(result)
def lcm(a,b):
   e= a * b / gcd(a,b)
   return e 
vysledek = lcm(4,6)    
print (vysledek)

def simplify(a,b):
 nsn=gcd(a,b)
 if b == 0:
    raise ValueError
 if b > 0: 
   mujvysledek=a//nsn,b//nsn
 if b < 0:
    b * -1
    mujvysledek=a//nsn,b//nsn
 return mujvysledek




print(simplify(2,4))
print(simplify(6,9))
print(simplify(10,5))
print(simplify(-2,4))
print(simplify(-2,4))
print(simplify(-2,-4))



class fraction:
    def __init__(self,numerator,denominator):
       self.numerator, self.denominator = simplify(numerator,denominator)
a=fraction(2,4)
print(a.numerator)
print(a.denominator)       