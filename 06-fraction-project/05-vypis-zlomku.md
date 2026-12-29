# Výpis zlomků

Matematické téma: Zápis zlomků.

Programátorské téma: Speciální metoda __str__.

## Zadání

Uprav třídu Fraction tak, aby bylo možné její objekty jednoduše vypisovat pomocí print().

Použij speciální metodu __str__.

```python
a = Fraction(1, 2)
b = Fraction(3, 1)
c = Fraction(-2, 5)

print(a)  # 1/2
print(b)  # 3
print(c)  # -2/5
```

Pokud je jmenovatel 1, vypiš pouze čitatel.

## Rozšíření

Vytvoř metodu to_mixed_number(), která převede zlomek na smíšené číslo.

```python
7/3 → 2 1/3
5/2 → 2 1/2
3/2 → 1 1/2
```