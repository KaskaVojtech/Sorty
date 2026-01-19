## 1. Bubble Sort

### Princip

Bubble Sort opakovaně prochází pole a porovnává sousední dvojice prvků. Pokud je levý prvek větší než pravý, dojde k jejich prohození.  
Po každé úplné iteraci se největší prvek z nesetříděné části přesune na konec pole. Algoritmus se opakuje tolikrát, kolik je délka pole, nebo dokud při průchodu nedojde k žádné výměně.

### Časová náročnost
- **INT:** `O(n²)`
- **STRING:** `O(n² · k)`


k = délka porovnávaného řetězce

### Měření

**INT**

- Algoritmus: BubbleSort
- Čas: `01:00:00.0006340`
- Timeout utnul sort: **ANO**
- Setřídění: **51,2955 %**

**STRING**

- Algoritmus: BubbleSort
- Čas: `01:00:00.0007394`
- Timeout utnul sort: **ANO**
- Setřídění: **52,6155 %**
---
## 2. Insertion Sort

### Princip

Insertion Sort rozděluje pole na setříděnou a nesetříděnou část.  
V každé iteraci vezme první prvek z nesetříděné části a porovnává jej s prvky v části setříděné. Jakmile najde správnou pozici, vloží prvek na dané místo a všechny větší prvky posune o jednu pozici doprava.  
Index setříděné části se následně zvětší.

### Časová náročnost

- **INT:** `O(n²)`
- **STRING:** `O(n² · k)`

k = délka řetězce

### Měření

**INT**
- Algoritmus: InsertionSort
- Čas: `01:00:00.0015924`
- Timeout utnul sort: **ANO**
- Setřídění: **65,5084 %**

**STRING**
- Algoritmus: InsertionSort
- Čas: `01:00:00.0017710`
- Timeout utnul sort: **ANO**
- Setřídění: **56,3720 %**
---
## 3. Selection Sort

### Princip

Selection Sort postupně vybírá **nejmenší prvek** z nesetříděné části pole a přesouvá jej na konec části setříděné.  
Pole je tedy rozděleno na setříděnou a nesetříděnou část. V každé iteraci algoritmus projde celou nesetříděnou část, najde minimum a vymění ho s prvním nesetříděným prvkem.

### Časová náročnost

- **INT:** `O(n²)`
- **STRING:** `O(n² · k)`

k = délka řetězce

### Měření

**INT**

- Algoritmus: SelectionSort
- Čas: `01:00:00.0023710`
- Timeout utnul sort: **ANO**
- Setřídění: **51,6517 %**

**STRING**

- Algoritmus: SelectionSort
- Čas: `01:00:00.0017710`
- Timeout utnul sort: **ANO**
- Setřídění: **56,3720 %**
---
## 4. Merge Sort

### Princip

Merge Sort je rekurzivní algoritmus.  
Pole se nejprve rozdělí na dvě poloviny, které se rekurzivně dělí, dokud nevzniknou pole o jednom prvku.  
Následně dochází ke slučování  – jednotlivé podpole se postupně spojují zpět dohromady tak, že se při spojování vždy zachovává správné pořadí prvků.  
Proces pokračuje, dokud není celé pole opět složeno a setříděno.

### Časová náročnost

- **INT:** `O(n log n)`
- **STRING:** `O(n log n · k)`

### Měření

**INT**
- Algoritmus: MergeSort
- Ukončeno: **DOBĚHLO**
- Čas: `00:00:02.1558658`
- Setříděno: **100,00 %**

**STRING**
- Algoritmus: MergeSort
- Čas: `00:00:06.7136524`
- Timeout utnul sort: **NE**
- Setříděno: **100,00 %**

---
## 5. Quick Sort

### Princip

Quick Sort je rekurzivní algoritmus, který pracuje s tzv. pivotem.  
Cílem je umístit pivot na jeho správnou pozici tak, aby:

- všechny prvky vlevo od pivotu byly menší,
- všechny prvky vpravo od pivotu byly větší.

Po rozdělení pole na dvě části se algoritmus rekurzivně aplikuje na levou i pravou část.

### Volba pivotu

Použita metoda mediánu tří prvků:

- vybere se první, prostřední a poslední prvek pole,
- z těchto tří se určí medián (prostřední hodnota),
- tento medián je zvolen jako pivot.

Tato metoda snižuje riziko špatného rozdělení pole a zlepšuje průměrný výkon algoritmu.

### Časová náročnost

- Nejlepší / průměrný případ:

    - INT: `O(n log n)`

    - STRING: `O(n log n · k)`

- Nejhorší případ (špatný pivot):

    - INT: `O(n²)`

    - STRING: `O(n² · k)`


### Měření

**INT**

- Algoritmus: QuickSort
- Ukončeno: **DOBĚHLO**
- Čas: `00:00:01.1032355`
- Setříděno: **100,00 %**

**STRING**

- Algoritmus: QuickSort
- Čas: `00:00:05.4847471`
- Timeout utnul sort: **NE**
- Setříděno: **100,00 %**
---
## 6. Heap Sort

### Princip

Nejprve se z pole vytvoří heap, kde je největší prvek vždy uložen v kořeni.  
Následně se kořen (největší prvek) vymění s posledním prvkem pole, zmenší se velikost heapu a struktura heapu se znovu opraví (heapify).  
Tento proces se opakuje, dokud není pole celé setříděno.

### Časová náročnost

- **INT:** `O(n log n)`
- **STRING:** `O(n log n · k)`

### Měření

**INT**
- Algoritmus: HeapSort
- Ukončeno: **DOBĚHLO**
- Čas: `00:00:02.5688254`
- Setříděno: **100,00 %**

**STRING**
- Algoritmus: HeapSort
- Čas: `00:00:12.1065125`
- Timeout utnul sort: **NE**
- Setříděno: **100,00 %**

---

## 7. Radix Sort

### Princip

Radix Sort je neporovnávací třídicí algoritmus.  
Nejprve se zjistí největší prvek v poli, aby bylo jasné, kolik řádů (jednotky, desítky, stovky…) je potřeba zpracovat.  
Algoritmus poté třídí prvky po jednotlivých řádech.
V každém kroku se používá stabilní pomocné třídění (Counting Sort), které zachovává relativní pořadí prvků se stejnou hodnotou na daném řádu.

### Časová náročnost

- **INT:** `O(n · d)`
    - d = počet číslic největšího čísla
- **STRING:** `O(n · k)`
    - k = délka řetězce (počet znaků)

### Měření

**INT**
- Algoritmus: RadixSort
- Ukončeno: **DOBĚHLO**
- Čas: `00:00:01.6827687`
- Setříděno: **100,00 %**

**STRING**
- Algoritmus: RadixSort
- Čas: `00:00:02.5204591`
- Timeout utnul sort: **NE**
- Setříděno: **100,00 %**

---
