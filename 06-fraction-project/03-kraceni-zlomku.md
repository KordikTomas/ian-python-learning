# Krácení zlomků

Matematické téma: Zlomky, rozšiřování a krácení.

Programátorské téma: Funkce vracející více hodnot, práce s celočíselnými čísly.

## Zadání
Vytvoř funkci simplify(numerator, denominator), která zkrátí zlomek na základní tvar.

Funkce:
1. Vypočítá největší společný dělitel čitatele a jmenovatele.
2. Vydělí obě čísla tímto dělitelem.
3. Vrátí nový čitatel a jmenovatel.

Zároveň zajisti, aby:
- jmenovatel nebyl nikdy záporný,
- záporné znaménko bylo vždy u čitatele,
- nebylo možné vytvořit zlomek se jmenovatelem nula.

## Příklady

```
simplify(2, 4)   → (1, 2)
simplify(6, 9)   → (2, 3)
simplify(10, 5)  → (2, 1)
simplify(-2, 4)  → (-1, 2)
simplify(2, -4)  → (-1, 2)
simplify(-2, -4) → (1, 2)
```