# MagFlow — zamówienia

Notatka projektowa z 8 grudnia 2026 r. Zbiera ustalenia z rozmowy i obu makiet, odniesienia do dokumentacji źródłowej oraz aktualny stan modeli. Szczegóły oznaczone jako propozycje lub otwarte decyzje wymagają potwierdzenia przed wdrożeniem.

## 1. Typy zamówień

| Typ | Znaczenie |
| --- | --- |
| **Zakup** | Kupujemy towar od kontrahenta i przyjmujemy go do naszego magazynu. Kontrahent może być naszym klientem w innej transakcji. |
| **Sprzedaż** | Sprzedajemy sam towar i wydajemy go odbiorcy. |
| **Usługa** | Pracujemy na materiale klienta. Możemy przyjąć materiał do magazynu, wykonać pracę i wydać efekt klientowi. |
| **Mieszane** | Sprzedajemy nasz towar razem z usługą w ramach jednego zamówienia, np. blachę wraz z cięciem albo maszynę z montażem. |
| **Wewnętrzne** | Własna praca lub ruch towaru, np. produkcja na zapas lub przesunięcie pomiędzy magazynami firmy. |
| **Serwis** | Diagnoza, naprawa lub konserwacja określonego sprzętu klienta. Serwis może odbyć się u nas lub na miejscu u klienta. |
| **Wynajem** | Wydajemy klientowi sprzęt na określony czas, przyjmujemy go po zwrocie i sprawdzamy stan oraz kompletność. |
| **Reklamacja** | Osobne zamówienie z obowiązkowym odnośnikiem do zamówienia pierwotnego. System określa wariant reklamacji na podstawie typu pierwotnego zamówienia. |

W tabeli **Typ** wyświetlamy jednowyrazową nazwę. W dialogu wyboru pod nazwą można pokazać krótki opis. Klient na zamówieniu i dostawca przy dostawie to niezależne role. Dostawcę wybiera się w zakładce **Dostawy**, przy konkretnej operacji przyjęcia. Dwie partie mogą pochodzić od różnych dostawców.

**Reklamacja** ma własny numer, pozycje i przebieg realizacji. W karcie **Terminy i powiązania** pokazujemy link do źródła. Przykładowo ze sprzedaży ZAM-123 powstaje zamówienie typu **Reklamacja**, a technicznie system traktuje je jako reklamację sprzedaży. Pracownik otwiera tę oś, żeby sprawdzić, kiedy towar wrócił i co dalej się z nim stało. Analogicznie typ źródłowy określa wariant dla usługi, zamówienia mieszanego i zakupu. Szczegółowe warianty i przejścia pozostają do ustalenia.

## 2. Tworzenie zamówienia

1. Na liście użytkownik klika **Dodaj zamówienie** i wybiera typ w dialogu przed kreatorem. Dla reklamacji wskazuje zamówienie pierwotne.
2. Krok **Informacje ogólne** zawiera datę zamówienia, klienta tam, gdzie ma zastosowanie, opcjonalny numer referencyjny oraz uwagi.
3. Krok **Plan realizacji** jest opcjonalny, a pola zależą od typu. Dla zakupu to np. oczekiwana data przyjęcia i planowany magazyn docelowy. Dla usługi to oczekiwany termin wykonania i przewidywana data dostarczenia materiału klienta. Dla wynajmu to okres wynajmu, dla wewnętrznego cel i ewentualne miejsce docelowe, a dla serwisu opis usterki lub zakres prac.
4. **Utwórz zamówienie** w drugim kroku zapisuje rekord w statusie **Nowe** i otwiera szczegóły. Pozycje dodaje się po utworzeniu. Przyjęcia, wydania i dokumenty rejestruje się podczas realizacji.

Dokumentacja wymaga co najmniej jednej poprawnej pozycji przed zatwierdzeniem. To pasuje do zapisu samego nagłówka jako **Nowe**. Dokumentacja wskazuje też walidację dostępności produktu, ilość dodatnią, zgodność jednostki, cenę co najmniej zero i logiczną kolejność dat. W dokumencie występuje podział na zamówienia przychodzące i wychodzące. Na ekranie wyboru typu stosujemy osiem nazw z sekcji 1, a kierunek ruchu magazynowego określamy przy konkretnej operacji. Numeracja zamówień i szczegółowy zakres edycji po zatwierdzeniu wymagają decyzji. [Zarządzanie zamówieniami](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/1. Zarządzanie zamówieniami.pdf>), sekcje 3, 5–7.

## 3. Statusy realizacji

| Typ | Uzgodniony główny przebieg |
| --- | --- |
| **Zakup** | Nowe → Potwierdzone → Do przyjęcia → Zrealizowane |
| **Sprzedaż** | Nowe → Potwierdzone → Kompletowane → Do wydania → Zrealizowane |
| **Usługa** | Nowe → Potwierdzone → Oczekujące → Procesowane → Do wydania → Zrealizowane |
| **Mieszane** | Nowe → Potwierdzone → Procesowane → Do wydania → Zrealizowane |
| **Wewnętrzne** | Nowe → Potwierdzone → Procesowane → Zrealizowane |
| **Serwis** | Nowe → Potwierdzone → Oczekujące → Diagnoza → Serwisowane → Do wydania → Zrealizowane |
| **Wynajem** | Nowe → Potwierdzone → Do wydania → Wynajęte → Zwrócone → Zrealizowane |
| **Reklamacja** | Przebieg zależy od typu zamówienia pierwotnego i sposobu załatwienia. Przykład naprawy to przyjęcie zwrotu → Procesowane → Do wydania → wydanie po naprawie. Nazwy i dokładne przejścia dla wariantów reklamacji są otwarte. |

| Status | Znaczenie |
| --- | --- |
| **Nowe**, **Potwierdzone** | Zamówienie jest zapisane i można je uzupełnić, a po sprawdzeniu danych i pozycji dopuszczamy je do realizacji. |
| **Do przyjęcia**, **Do wydania** | Towar pozostał do przyjęcia lub wydania. Obsługa partii aktualizuje ilości, np. „Przyjęto 60 ze 100 szt.”. |
| **Kompletowane** | Magazyn przygotowuje towar do wydania. |
| **Oczekujące** | Czekamy na materiał klienta albo sprzęt do serwisu. Gdy już jest dostępny, można przejść od potwierdzenia do pracy lub diagnozy. |
| **Procesowane** | Trwa usługa, produkcja albo operacja wewnętrzna. |
| **Diagnoza**, **Serwisowane** | Ustalenie stanu i zakresu prac, a następnie wykonanie prac. Sama diagnostyka pomija **Serwisowane**. Praca u klienta pomija **Do wydania**. |
| **Wynajęte**, **Zwrócone** | Sprzęt jest u klienta, a po zwrocie czeka na sprawdzenie. |
| **Zrealizowane** | Wykonano cały uzgodniony zakres. Ostatnim krokiem może być kompletne przyjęcie, wydanie, zakończenie pracy albo sprawdzenie zwrotu. |
| **Zamknięte** | Zrealizowano część i podjęto decyzję o zakończeniu bez wykonywania reszty. |
| **Anulowane** | Zrezygnowano przed faktycznym przyjęciem, wydaniem albo rozpoczęciem pracy. Dokumentacja przewiduje podanie powodu anulowania. |

Nagłówek zamówienia ma poziomy pasek etapów z makiety. Zakładka **Historia** pokazuje poszczególne zdarzenia chronologicznie, z datą i wykonawcą. Status zamówienia oraz gotowość poszczególnych pozycji służą różnym widokom. Jedna pozycja może już być do wydania, gdy druga czeka na materiał.

## 4. Nawigacja i ekran zamówienia

| Widok modułu | Zawartość |
| --- | --- |
| **Lista zamówień** | Dodawanie, wyszukiwanie i otwieranie zamówień. Filtry typu i statusu oraz szybkie widoki **Otwarte**, **Po terminie** i **Zakończone**. Reklamacje można wyszukać filtrem typu. |
| **Realizacja** | Lista pracy dla wielu zamówień. Każdy wiersz to pozycja zamówienia. Na początek dwa widoki opisane poniżej. |
| **Archiwum** | Zamówienia ręcznie odłożone z bieżącej listy. Zamknięcie biznesowe kieruje zamówienie do widoku **Zakończone**. |

| Widok Realizacji | Warunek widoczności | Akcja |
| --- | --- | --- |
| **Do przyjęcia** | Potwierdzona pozycja ma oczekiwaną ilość pozostałą do przyjęcia. Tabela pokazuje numer zamówienia, towar, termin, ilość oczekiwaną, przyjętą i pozostałą. | **Przyjmij** otwiera formularz przyjęcia w zakładce **Dostawy**, z wybraną pozycją. |
| **Do wydania** | Pozycja ma dodatnią ilość gotową do wydania. Tabela pokazuje numer zamówienia, towar, termin, ilość wydaną i ilość gotową do wydania teraz. | **Wydaj** otwiera formularz wydania w zakładce **Dostawy**, z wybraną pozycją. |

Po zatwierdzeniu operacji tabela przelicza ilości. Jeżeli pozostała ilość wynosi zero lub skończyła się gotowa partia, pozycja znika z odpowiedniej kolejki. Pusty widok pokazuje krótki komunikat. Oba widoki korzystają z jednego układu tabeli. Wybrany widok określa warunek widoczności, kolumny i akcję, dzięki czemu później można dodać np. **Do procesowania**.

| Zakładka zamówienia | Zawartość |
| --- | --- |
| **Pozycje** | Ekran domyślny z makiety. Nad tabelą są karty **Kontrahent**, **Terminy i powiązania** oraz **Podsumowanie**. Wspólny nagłówek pokazuje numer, typ i pasek etapów. |
| **Procesy** | Powiązane procesy, ich etapy i postęp pracy. Zakładka ma zastosowanie, gdy zamówienie obejmuje proces. |
| **Dostawy** | Jedna historia przyjęć i wydań, z datą, kontrahentem danej operacji, magazynem i dokumentem. |
| **Dokumenty** | Lista wszystkich dokumentów związanych z zamówieniem i ich podgląd. |
| **Historia** | Kto i kiedy utworzył, zatwierdził lub zmienił zamówienie, edytował pozycję albo zarejestrował operację. |

Karty na domyślnym ekranie pełnią funkcję podsumowania danych ogólnych. Osobną zakładkę **Ustalenia** warto rozważyć, jeśli pojawi się osobny zestaw warunków do regularnej edycji, np. instrukcje odbioru albo warunki zwrotu wynajmu.

## 5. Szczegóły pozycji i płatność

**Modal Szczegóły** otwierany z wiersza zawiera nazwę, kod i ilość pozycji, uwagi oraz dynamiczne parametry powiązanego procesu, pogrupowane według jego etapów. Dla etapu **Cięcie** mogą to być długość, szerokość i tolerancja. Akcje to **Zapisz** i **Anuluj**. Po zamknięciu wracamy do wiersza. Zakładka **Procesy** służy do obserwowania i prowadzenia pracy w ramach całego zamówienia.

**Propozycja płatności** to ręczna informacja w karcie **Podsumowanie**, pod wartością brutto. Robocze wartości to **Nieustalona**, **Do zapłaty**, **Częściowa**, **Opłacona** i **Nie dotyczy**. Zamówienie może być **Zrealizowane**, a płatność nadal **Do zapłaty**. Przy zakupie płacimy dostawcy, przy sprzedaży oczekujemy zapłaty od klienta. Ewidencja kwot wpłat i wyliczanie salda to otwarta decyzja.

## 6. Dostawy, PZ i WZ

1. **Dostawy → Dodaj przyjęcie** otwiera kreator z danymi dostawcy, datą faktycznego przyjęcia, magazynem docelowym i opcjonalnym numerem dokumentu dostawcy. Następny krok pokazuje pozycje zamówienia oraz pozwala wpisać faktycznie odebrane ilości.
2. **Dostawy → Dodaj wydanie** działa analogicznie dla odbiorcy, magazynu źródłowego i faktycznie wydanej ilości. Obejmuje wysyłkę oraz odbiór osobisty.
3. System wybiera dokument według operacji. Dla zwykłego przyjęcia zewnętrznego jest to **PZ**, dla wydania zewnętrznego **WZ**. **MM** odpowiada przesunięciu pomiędzy magazynami. Jedno zamówienie może mieć kilka PZ i WZ, po jednym dla odpowiednich partii.
4. Zatwierdzenie przyjęcia lub wydania zapisuje operację, dokument i ruch magazynowy jako spójną całość. Ilości wpisuje się raz. PZ przy dostawie 60 ze 100 sztuk obejmuje 60 sztuk, a zamówienie pozostaje **Do przyjęcia** z pozostałymi 40.
5. Z **Dokumenty → Dodaj dokument** typ wybiera się przed otwarciem formularza. Wybór PZ albo WZ prowadzi do tego samego kreatora z uzupełnionym zamówieniem. Ewentualny skrót w nagłówku prowadzi do tej samej operacji. Gotowy dokument otwiera się zarówno z wiersza dostawy, jak i z listy **Dokumenty**.

**Rozbieżność źródeł.** Przykład w dokumentacji magazynu łączy wystawienie PZ/WZ i zmianę stanu z zatwierdzeniem zamówienia. W ustalonym przebiegu potwierdzenie zamówienia dopuszcza realizację, a stan oraz faktycznie przyjęte lub wydane ilości zmienia zatwierdzenie konkretnej operacji. To pozwala ewidencjonować dostawy w partiach. Podobnie zakończenie obróbki w usłudze kieruje pozycję do wydania, a realizację całego zamówienia domyka wydanie. [Zarządzanie magazynem](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/4. Zarządzanie magazynem.pdf>), sekcje 3–4. [Zarządzanie dokumentami](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/2. Zarządzanie dokumentami.pdf>), sekcje 3–4 i 6.

## 7. Stan kodu i decyzje do dalszej pracy

- **Kod.** `Order` wymaga obecnie jednego `ContractorId`, dopuszcza `Unknown`, `Active` i `Deleted` i ma kolekcje pozycji, dostaw oraz dokumentów. `OrderDelivery` ma obowiązkowe `SupplierId` i `DocumentId`, a `OrderDeliveryItem` wskazuje pozycję zamówienia. `Process` wskazuje zamówienie, a wartości parametrów należą do etapów procesu. Powiązanie reklamacji z zamówieniem pierwotnym, przypisanie procesu do pozycji, status płatności i obsługa obu kierunków dostaw wymagają doprojektowania. Główny UI zamówień składa się z menu i tabeli, a archiwum ma postać szkieletu. [Order](../../MagFlow.Domain/CompanyScope/Order.cs) · [OrderDelivery](../../MagFlow.Domain/CompanyScope/OrderDelivery.cs) · [Process](../../MagFlow.Domain/CompanyScope/Process.cs) · [Orders](../../MagFlow.Web/Pages/Modules/Orders/Orders.razor)
- **Dostawca przed dostawą.** Ustalić sposób przygotowania zamówienia zakupu dla dostawcy, gdy trzeba je wysłać przed pierwszą fizyczną dostawą. Ustalona lokalizacja dostawcy w interfejsie to zakładka **Dostawy**.
- **Granice realizacji.** Ustalić zasady nadwyżek i niedoborów, powtarzających się produktów z różnymi parametrami, korekt po przyjęciu lub wydaniu i sposobu liczenia gotowości do wydania. Dokument zamówień opisuje blokadę edycji po zatwierdzeniu, a w tabeli ról przewiduje ograniczone wyjątki dla osoby decyzyjnej.
- **Własność i przepływ.** Dopracować ewidencję materiału klienta, zwrotów z reklamacji i wynajmu, dokumenty dla tych operacji oraz powiązanie wejść i wyjść procesu z pozycjami. Lokalizacja w magazynie i własność towaru są osobnymi danymi. Dla wynajmu omówiono wydanie naszego sprzętu klientowi. Wynajem sprzętu od kontrahenta pozostaje do decyzji.
- **Zakres pierwszego wdrożenia.** Koncepcja zalicza do MVP usługę, zamówienie handlowe, zakup i wewnętrzne. **Mieszane** odpowiada zamówieniu handlowemu z koncepcji. Sprzedaż, serwis, wynajem i reklamacja należą do aktualnego projektu typów, a kolejność wdrażania wymaga uzgodnienia. Dokumentacja opisuje także automatyzację planowania, raporty i logistykę jako szerszy zakres.
- **Dostęp i audyt.** Dokumentacja wyróżnia tworzenie i edycję, zatwierdzanie, fizyczną realizację oraz kontrolę. Przy wdrożeniu przełożyć je na obecne uprawnienia modułowe MagFlow i dostęp do danych bieżącej firmy. W historii zapisywać wykonawcę i czas operacji. [Opis użytkowników i ról](<../../../Dokumentacja/Folder/5. Opis użytowników i ról/Opis użytkowników i ról.pdf>) · [Zarządzanie użytkownikami](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/7. Zarządzanie użytkownikami.pdf>) · [Wymagania niefunkcjonalne](<../../../Dokumentacja/Folder/6. Opis wymagań niefunkcjonaonych/Opis wymagań niefunkcjonalnych.pdf>)

## 8. Materiały źródłowe

Przegląd objął 18 PDF i 5 obrazów z katalogu `F:/MagFlow/Dokumentacja/Folder`, a także makiety załączone do rozmowy. Dokumenty źródłowe opisują wizję i wymagania. W sekcji 7 stan implementacji pochodzi z bieżącego kodu.

- **Koncepcja i scenariusze.** [Koncepcja](<../../../Dokumentacja/Folder/1. Koncepcja/Koncepcja.pdf>), sekcje 5, 8–9. [User stories](<../../../Dokumentacja/Folder/2. User stories/User stories.pdf>), w szczególności scenariusze 1–3, 6–11, 22–29, 34 i 39–40. [Mapa modułów](<../../../Dokumentacja/Folder/4. Mapa modułów/Mapa modułów.pdf>) pokazuje zależności zamówień z dokumentami, magazynem, kontrahentami, towarami, procesami, planem produkcji i raportami.
- **Moduły wykonawcze.** [Zamówienia](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/1. Zarządzanie zamówieniami.pdf>), [Dokumenty](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/2. Zarządzanie dokumentami.pdf>), [Towary](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/3. Zarządzanie towarami.pdf>), [Magazyn](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/4. Zarządzanie magazynem.pdf>) i [Procesy](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/6. Zarządzanie procesami.pdf>) opisują pozycje, rejestrowanie ruchów, parametry i historię realizacji. [Maszyny](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/5. Zarządzanie maszynami.pdf>) uczestniczą w realizacji przez procesy. Z [ewidencji czasu pracy](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/9. ewidencja czasu pracy.pdf>) wynika możliwość powiązania czasu operatora z czynnością.
- **Planowanie i raportowanie.** [Plan produkcji](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/8. Plan produkcji.pdf>), [Raporty](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/10. Raporty.pdf>), [Logistyka](<../../../Dokumentacja/Folder/3. Zarządzanie modułami/11. Zarządzanie logistyką.pdf>) i [roadmapa MVP](<../../../Dokumentacja/Folder/8. Backlog i roadmapa MVP/Screenshot 2025-11-02 at 17.57.06.png>) opisują dalsze zależności, w tym zapotrzebowanie, terminowość i transport wielu zamówień.
- **Role i wymagania.** Trzy dokumenty wymienione przy dostępie i audycie w sekcji 7.
- **Modele danych.** [CoreDb](<../../../Dokumentacja/Folder/7. Model bazy danych/1. CoreDb.pdf>) opisuje kontekst firm, użytkowników i audytu. [CompanyDb](<../../../Dokumentacja/Folder/7. Model bazy danych/2. CompanyDb.pdf>) i cztery zbliżenia [góra lewa](<../../../Dokumentacja/Folder/7. Model bazy danych/CompanyDb_top_left.png>), [góra prawa](<../../../Dokumentacja/Folder/7. Model bazy danych/CompanyDb_top_right.png>), [dół lewy](<../../../Dokumentacja/Folder/7. Model bazy danych/CompanyDb_bottom_left.png>) i [dół prawy](<../../../Dokumentacja/Folder/7. Model bazy danych/CompanyDb_bottom_right.png>) pokazują związki zamówień, dostaw, pozycji, dokumentów, procesów i magazynu.
