using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "aa_codcage", "aa_codcope")]
[Table("apagenti")]
public partial class apagenti
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice agente
    /// </summary>
    [Key]
    public short aa_codcage { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string aa_serie { get; set; } = null!;

    /// <summary>
    /// Abilita fornitori
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag1 { get; set; } = null!;

    /// <summary>
    /// Abilita clienti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag2 { get; set; } = null!;

    /// <summary>
    /// Abilita files
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag3 { get; set; } = null!;

    /// <summary>
    /// Abilita articoli
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag4 { get; set; } = null!;

    /// <summary>
    /// Abilita inserimento ordini
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag5 { get; set; } = null!;

    /// <summary>
    /// Abilita CRM
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag6 { get; set; } = null!;

    /// <summary>
    /// Abilita MapView
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag7 { get; set; } = null!;

    /// <summary>
    /// Abilita desktop consolle
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag8 { get; set; } = null!;

    /// <summary>
    /// Abilita data warehouse
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag9 { get; set; } = null!;

    /// <summary>
    /// Incassi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag10 { get; set; } = null!;

    /// <summary>
    /// Catalogo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag11 { get; set; } = null!;

    /// <summary>
    /// Storico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag12 { get; set; } = null!;

    /// <summary>
    /// Invia email nuovo ordine al cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag13 { get; set; } = null!;

    /// <summary>
    /// Abilita girovisite
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag14 { get; set; } = null!;

    /// <summary>
    /// salvataggio in rubrica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag15 { get; set; } = null!;

    /// <summary>
    /// Mesi storico documenti
    /// </summary>
    public short aa_mesistoricodoc { get; set; }

    /// <summary>
    /// Mesi storico ordini
    /// </summary>
    public short aa_mesistoricoord { get; set; }

    /// <summary>
    /// Mesi storico offerte
    /// </summary>
    public short aa_mesistoricooff { get; set; }

    /// <summary>
    /// Abilita la modifica dello sconto 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_scont1_enb { get; set; } = null!;

    /// <summary>
    /// Abilita la modifica dello sconto 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_scont2_enb { get; set; } = null!;

    /// <summary>
    /// Abilita la modifica dello sconto 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_scont3_enb { get; set; } = null!;

    /// <summary>
    /// Abilita la modifica dello sconto 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_scont4_enb { get; set; } = null!;

    /// <summary>
    /// Abilita la modifica dello sconto 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_scont5_enb { get; set; } = null!;

    /// <summary>
    /// Abilita la modifica dello sconto 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_scont6_enb { get; set; } = null!;

    /// <summary>
    /// Abilita la visualizzazione dello sconto 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_scont1_vis { get; set; } = null!;

    /// <summary>
    /// Abilita la visualizzazione dello sconto 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_scont2_vis { get; set; } = null!;

    /// <summary>
    /// Abilita la visualizzazione dello sconto 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_scont3_vis { get; set; } = null!;

    /// <summary>
    /// Abilita la visualizzazione dello sconto 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_scont4_vis { get; set; } = null!;

    /// <summary>
    /// Abilita la visualizzazione dello sconto 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_scont5_vis { get; set; } = null!;

    /// <summary>
    /// Abilita la visualizzazione dello sconto 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_scont6_vis { get; set; } = null!;

    /// <summary>
    /// Visualizza codice pagamento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_codpaga_vis { get; set; } = null!;

    /// <summary>
    /// Abilita la modifica del codice pagamento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_codpaga_enb { get; set; } = null!;

    /// <summary>
    /// Abilita la modifica della descrizione articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_desart_enb { get; set; } = null!;

    /// <summary>
    /// Abilita la visualizzazione dell&apos;ultimo prezzo di vendita
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_ultprezzivendita_vis { get; set; } = null!;

    /// <summary>
    /// Abilita la visualizzazione dell&apos;ultimo prezzo di acquisto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_ultprezziacquisto_vis { get; set; } = null!;

    /// <summary>
    /// Abilita la visualizzazione della giacenza
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_giacenza_vis { get; set; } = null!;

    /// <summary>
    /// Abilita la visualizzazione degli sconti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_sconti_vis { get; set; } = null!;

    /// <summary>
    /// Abilita la visualizzazione dei listini
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_listini_vis { get; set; } = null!;

    /// <summary>
    /// Utilizza il listino attuale in fase di ordine da storico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_storico_prezzo_listino { get; set; } = null!;

    /// <summary>
    /// Abilita la modifica del prezzo in fase di ordine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_modifica_prezzo { get; set; } = null!;

    /// <summary>
    /// Email di notifica nuovo ordine
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? aa_email { get; set; }

    /// <summary>
    /// Capo area
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_capoarea { get; set; } = null!;

    /// <summary>
    /// Abilita creazione clienti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_creacli { get; set; } = null!;

    /// <summary>
    /// Codice Mastro nuovi clienti
    /// </summary>
    public int aa_codmast { get; set; }

    /// <summary>
    /// Visualizza solo listino di default del conto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag16 { get; set; } = null!;

    /// <summary>
    /// Firma ordine obbligatoria
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag17 { get; set; } = null!;

    /// <summary>
    /// Abilita customer service
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag18 { get; set; } = null!;

    /// <summary>
    /// Firma rapporto custmer service obbligatoria
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag19 { get; set; } = null!;

    /// <summary>
    /// Customer service admin
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag20 { get; set; } = null!;

    /// <summary>
    /// Visualizza Clienti/Dest/Ordini/Doc/Off; Se attiva:  solo quelli con agente1 altrimenti se disattiva: solo quelli con agente1 OR agente2.. OR agente5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_soloagente1 { get; set; } = null!;

    /// <summary>
    /// Se attiva: in un cliente visualizzo tutte le sue Dest/Doc/Ord/Off, viceversa se disattiva: sulo quelli impostati in aa_soloagente1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_tuttedestdiv { get; set; } = null!;

    /// <summary>
    /// Se attiva rende obbligatoria la destinazione diversa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_destdivrich { get; set; } = null!;

    /// <summary>
    /// Utilizza pagamento corrente storico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag33 { get; set; } = null!;

    /// <summary>
    /// Codice operaio
    /// </summary>
    [Key]
    public short aa_codcope { get; set; }

    /// <summary>
    /// Invia email aggiornamento attivita customer service
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag21 { get; set; } = null!;

    /// <summary>
    /// Agenda
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag22 { get; set; } = null!;

    /// <summary>
    /// Chiusura chiamate
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag23 { get; set; } = null!;

    /// <summary>
    /// Leads
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag24 { get; set; } = null!;

    /// <summary>
    /// Acquisisci da CRIBIS
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag25 { get; set; } = null!;

    /// <summary>
    /// Prendi in carico attività di altri opera
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag26 { get; set; } = null!;

    /// <summary>
    /// Prendi in carico attività non assegnate
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag27 { get; set; } = null!;

    /// <summary>
    /// Rilascia attività
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag28 { get; set; } = null!;

    /// <summary>
    /// Gestione note
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag29 { get; set; } = null!;

    /// <summary>
    /// Notifica scaduto seleziona cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag30 { get; set; } = null!;

    /// <summary>
    /// Crea leads
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag31 { get; set; } = null!;

    /// <summary>
    /// Crea obiettivi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag32 { get; set; } = null!;

    /// <summary>
    /// Gestione chiamate
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag34 { get; set; } = null!;

    /// <summary>
    /// Nuova chiamat
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag35 { get; set; } = null!;

    /// <summary>
    /// Nuova attività
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag36 { get; set; } = null!;

    /// <summary>
    /// Gestione quantità/U.M
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag37 { get; set; } = null!;

    /// <summary>
    /// Non riportare dati omaggio (sez. storico)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag38 { get; set; } = null!;

    /// <summary>
    /// visualizza tutte le scadenze
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag39 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag40 { get; set; } = null!;

    /// <summary>
    /// Codice Causale CG Incassi
    /// </summary>
    public short aa_caupaga { get; set; }

    /// <summary>
    /// Tipo documento, 0 Tutti, 1 Impegno cliente, 2 Preventivo
    /// </summary>
    public short aa_abilitatipidoc { get; set; }

    /// <summary>
    /// Articoli bloccati (1 = non mostrarli, 2 = mostra ma non seleziona, 3 = mostra e seleziona)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_articolibloccati { get; set; } = null!;

    /// <summary>
    /// Nascondi prezzi e importi CS
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_csnascprezimp { get; set; } = null!;

    /// <summary>
    /// Visualizza nella home i prodotti piu venduti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_homeprodven { get; set; } = null!;

    /// <summary>
    /// Visualizza nella home il fatturato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_homefatt { get; set; } = null!;

    /// <summary>
    /// Visualizza nella home il fatturato cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_homefattclie { get; set; } = null!;

    /// <summary>
    /// Visualizza il prezzo di listino nel catalogo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_catalogoprezzlis { get; set; } = null!;

    /// <summary>
    /// Visualizza firma operaio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_firmaop { get; set; } = null!;

    /// <summary>
    /// Mesi di attività da sincronizzare
    /// </summary>
    public int aa_mesiattivitsincr { get; set; }

    /// <summary>
    /// Tipo di pagamento predefinito per nuovi clienti (creati in business UP)
    /// </summary>
    public int aa_tippagampredef { get; set; }

    /// <summary>
    /// Abilita multiditta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_flag41 { get; set; } = null!;

    /// <summary>
    /// Copia le note di anagrafica nelle note testata documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_cpnoteanagratestdoc { get; set; } = null!;

    /// <summary>
    /// Visualizza popup ordine articolo giacenza negativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_popuparticogiac { get; set; } = null!;

    /// <summary>
    /// Visualizzazione agevolata promozioni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_visualizzpromozioni { get; set; } = null!;

    /// <summary>
    /// Abilita chiusura veloce attività
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_chiusura_multipla_attivita { get; set; } = null!;

    /// <summary>
    /// Abilita invio estratto conto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_inviaestrattoconto { get; set; } = null!;

    /// <summary>
    /// Abilita verifica fido
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_verificafido { get; set; } = null!;

    /// <summary>
    /// Abilita stampa estratto conto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_stampaestrattoconto { get; set; } = null!;

    /// <summary>
    /// Abilita la gestione dell&apos;evaso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string aa_gestioneevaso { get; set; } = null!;
}
