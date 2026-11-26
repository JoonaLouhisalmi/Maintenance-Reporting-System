# Maintenance Reporting System – Vikailmoitusjärjestelmä

## Yleiskuvaus

Teollisuusympäristöön, erityisesti saha- ja puunjalostusteollisuuteen suunniteltu selainpohjainen vikailmoitusjärjestelmä.

Sovellus mahdollistaa vikailmoitusten tekemisen, kunnossapitotöiden hallinnan sekä vikojen ja tehtyjen huoltotöiden dokumentoinnin yhdessä järjestelmässä.

## Projektin tausta

Projektin lähtökohtana on oma käytännön kokemukseni sahateollisuudesta ja tuotantoympäristössä havaitsemani kunnossapidon tiedonkulun haasteet.

Tavoitteena on korvata viestisovellusten kautta tapahtuva hajautettu vikailmoittaminen keskitetyllä järjestelmällä, jossa ilmoitusten tilaa ja tehtyjä toimenpiteitä voidaan seurata.

## Ominaisuudet

- Vikailmoitusten tekeminen ilman kirjautumista
- Kuva- ja videoliitteet
- Kunnossapitotöiden hallinta
- Töiden osoittaminen vastuuhenkilöille
- Vikailmoitusten tilaseuranta
- Kommentointi
- Tehtyjen toimenpiteiden dokumentointi
- Huoltohistoria, haku ja suodatus
- Käyttäjähallinta ja roolipohjaiset käyttöoikeudet
- Responsiivinen käyttöliittymä
- PWA-tuki

## Käytetyt teknologiat

| Osa-alue | Teknologia |
|---|---|
| Frontend | Angular, TypeScript, HTML, CSS |
| Backend | C#, ASP.NET Core Web API |
| Tietokanta | MySQL |
| ORM | Entity Framework Core |
| Autentikointi | Cookie-based authentication |
| Kontitus | Docker, Docker Compose |
| Web-palvelin | Nginx |
| Reverse proxy ja HTTPS | Caddy |
| Palvelinympäristö | Ubuntu Linux |
| Versionhallinta | Git, GitHub |

## Arkkitehtuuri

Sovellus koostuu erillisestä frontendistä, backendistä ja tietokannasta.

Angular-käyttöliittymä kommunikoi ASP.NET Core -backendin kanssa REST API:n kautta. Backend vastaa sovelluslogiikasta, autentikoinnista, käyttöoikeuksista, tietojen validoinnista ja tietokantaoperaatioista.

Tietokannan käsittelyyn ja migraatioihin käytetään Entity Framework Corea.

Sovellus on kontitettu Dockerilla ja julkaistu testattavaksi pilvipohjaiseen Linux-palvelinympäristöön.

```mermaid
flowchart TD
    U["Käyttäjä – selain / PWA"]
    C["Caddy – HTTPS ja reverse proxy"]

    subgraph Docker["Docker Compose"]
        C
        F["Nginx – Angular / TypeScript"]
        B["ASP.NET Core Web API / C#"]
        D[("MySQL")]
        S[("Liitetiedostojen tallennus")]

        C -->|"Käyttöliittymä"| F
        C -->|"/api/* ja /uploads/*"| B
        B -->|"Entity Framework Core"| D
        B --> S
    end

    U -->|"HTTPS"| C
```

## Tietokantarakenne

Tietokanta koostuu viidestä taulusta. Vikailmoituksiin
liittyvät liitetiedostot, kommentit ja tilamuutokset
tallennetaan omiin tauluihinsa.

```mermaid
erDiagram
    Issues ||--o{ Attachments : contains
    Issues ||--o{ Comments : contains
    Issues ||--o{ StatusHistories : contains

    Issues {
        bigint Id PK
        string Description
        string ReporterName
        string Status
        datetime CreatedAt
        datetime CompletedAt
        string ResolutionDescription
        datetime CancelledAt
        string CancellationReason
        bigint AssignedToUserId
        string AssignedToName
    }

    Users {
        bigint Id PK
        string Name
        string Username UK
        string PasswordHash
        string Role
        boolean Active
        datetime CreatedAt
    }

    Attachments {
        bigint Id PK
        bigint IssueId FK
        string OriginalFileName
        string StoredFileName
        string ContentType
        string FilePath
        datetime CreatedAt
    }

    Comments {
        bigint Id PK
        bigint IssueId FK
        string Text
        bigint AuthorUserId
        string AuthorName
        datetime CreatedAt
    }

    StatusHistories {
        bigint Id PK
        bigint IssueId FK
        string Status
        bigint ChangedByUserId
        string ChangedByName
        datetime ChangedAt
    }
```

## Tietoturva

- Roolipohjaiset käyttöoikeudet
- Secure- ja HttpOnly-evästeet tuotantoympäristössä
- Salasanojen hajautus
- API-pyyntöjen määrän rajoittaminen
- Tiedostojen tyypin, koon ja tiedostotunnisteen validointi
- Liitetiedostojen käyttöoikeuksien tarkistaminen
- Ympäristömuuttujiin perustuva konfigurointi
- HTTPS ja HTTP-tietoturvaotsakkeet

## Käyttöliittymä

### Vikailmoituksen tekeminen

![Vikailmoitus](docs/screenshots/report-issue.png)

### Huollon työjono

![Huolto](docs/screenshots/maintenance.png)

### Vikailmoituksen tiedot

![Vikailmoituksen tiedot](docs/screenshots/issue-details.png)

### Huoltohistoria

![Historia](docs/screenshots/history.png)

### Käyttäjähallinta

![Käyttäjähallinta](docs/screenshots/admin.png)

## Jatkokehitys

Mahdollisia jatkokehityskohteita:

- Tuotantolinjarekisteri
- Linjakohtainen vikojen ja huoltotöiden historia
- Teknisten dokumenttien hallinta
- Ennakkohuolto
- Kunnossapidon raportointi

## Projektin nykytila

Vikailmoitusjärjestelmän keskeiset toiminnallisuudet on toteutettu ja sovellusta on testattu pilvipalvelimella.

Tämä repository on projektin julkinen esittelyversio.