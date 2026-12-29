# Vytvoření vlastní třídy Fraction

Matematické téma: Zlomky a jejich reprezentace.

Programátorské téma: Třídy, objekty, konstruktor, atributy.

Zadání

Vytvoř vlastní třídu Fraction, která bude reprezentovat matematický zlomek.

Třída bude obsahovat:
- numerator – čitatel,
- denominator – jmenovatel.

Při vytváření objektu bude možné zadat čitatel a jmenovatel:

```python
a = Fraction(1, 2)
b = Fraction(3, 4)
```

Použij konstruktor __init__.

Požadavky
1. Objekt musí uchovávat čitatel a jmenovatel.
2. Jmenovatel nesmí být nula.
3. Při vytvoření objektu musí dojít k automatickému zkrácení zlomku.
4. Záporné znaménko musí být vždy u čitatele.

```python
a = Fraction(2, 4)

print(a.numerator)    # 1
print(a.denominator)  # 2
```

Rozšíření
- Umožni vytvořit zlomek pouze zadáním čitatele. Výchozí jmenovatel bude 1.
- Vyzkoušej vytvoření několika různých objektů a ověř, že se jejich hodnoty navzájem neovlivňují.