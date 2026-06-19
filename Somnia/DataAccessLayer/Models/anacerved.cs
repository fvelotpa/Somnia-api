using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dati anagrafici forniti da PayLine Cerved
/// </summary>
[PrimaryKey("codditt", "anc_conto")]
[Table("anacerved")]
public partial class anacerved
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice conto
    /// </summary>
    [Key]
    public int anc_conto { get; set; }

    /// <summary>
    /// Natura giuridica
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? anc_natgiur { get; set; }

    /// <summary>
    /// Cod. ATECO
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? anc_ateco { get; set; }

    /// <summary>
    /// Stato attività
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_statoatt { get; set; }

    /// <summary>
    /// Fido PayLine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_fidopl { get; set; }

    /// <summary>
    /// Decisione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? anc_decisione { get; set; }

    /// <summary>
    /// Valutazione tempi pagamento
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_valtempip { get; set; }

    /// <summary>
    /// Giorni pattuiti
    /// </summary>
    public int anc_ggpattuiti { get; set; }

    /// <summary>
    /// Giorni ritardo
    /// </summary>
    public int anc_ggritardo { get; set; }

    /// <summary>
    /// Fatturato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_fatturato { get; set; }

    /// <summary>
    /// Fatturato mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_fatturatom { get; set; }

    /// <summary>
    /// Scaduto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_scaduto { get; set; }

    /// <summary>
    /// Esposizione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_esposiz { get; set; }

    /// <summary>
    /// Score situazione economico/finanziaria
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_score { get; set; }

    /// <summary>
    /// Score negativi
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_scoren { get; set; }

    /// <summary>
    /// Score rischio ns. consultazioni
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_scorer { get; set; }

    /// <summary>
    /// Score consistenza immobiliare
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_scorec { get; set; }

    /// <summary>
    /// Score profilo strutturale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_scorep { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento CERVED
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? anc_ultagg { get; set; }

    /// <summary>
    /// Cerved group score
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal anc_cgs { get; set; }

    /// <summary>
    /// Descrizione cerved group score
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_cgsdescr { get; set; }

    /// <summary>
    /// Data scadenza monitoraggio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? anc_dtscadmon { get; set; }

    /// <summary>
    /// Posta elettronica certificata
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? anc_pec { get; set; }

    /// <summary>
    /// Fido Certificato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_fidocert { get; set; }

    /// <summary>
    /// Origine: P=Payline, I=ITrade
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string anc_origine { get; set; } = null!;

    /// <summary>
    /// Numero dipendenti
    /// </summary>
    public int anc_numdip { get; set; }

    /// <summary>
    /// Rating Cribis D&amp;B
    /// </summary>
    public int anc_cribrating { get; set; }

    /// <summary>
    /// Cribis Failure Score
    /// </summary>
    public int anc_cribfailscore { get; set; }

    /// <summary>
    /// Cribis Delinquency Score
    /// </summary>
    public int anc_cribdelscore { get; set; }

    /// <summary>
    /// Cribis Paydex Score
    /// </summary>
    public int anc_cribpayscore { get; set; }

    /// <summary>
    /// Campo testo libero 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib1 { get; set; }

    /// <summary>
    /// Campo testo libero 2
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib2 { get; set; }

    /// <summary>
    /// Campo testo libero 3
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib3 { get; set; }

    /// <summary>
    /// Campo testo libero 4
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib4 { get; set; }

    /// <summary>
    /// Campo testo libero 5
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib5 { get; set; }

    /// <summary>
    /// Campo testo libero 6
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib6 { get; set; }

    /// <summary>
    /// Campo testo libero 7
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib7 { get; set; }

    /// <summary>
    /// Campo testo libero 8
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib8 { get; set; }

    /// <summary>
    /// Campo testo libero 9
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib9 { get; set; }

    /// <summary>
    /// Campo testo libero 10
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib10 { get; set; }

    /// <summary>
    /// Campo testo libero 11
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib11 { get; set; }

    /// <summary>
    /// Campo testo libero 12
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib12 { get; set; }

    /// <summary>
    /// Campo testo libero 13
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib13 { get; set; }

    /// <summary>
    /// Campo testo libero 14
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib14 { get; set; }

    /// <summary>
    /// Campo testo libero 15
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib15 { get; set; }

    /// <summary>
    /// Campo testo libero 16
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib16 { get; set; }

    /// <summary>
    /// Campo testo libero 17
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib17 { get; set; }

    /// <summary>
    /// Campo testo libero 18
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib18 { get; set; }

    /// <summary>
    /// Campo testo libero 19
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib19 { get; set; }

    /// <summary>
    /// Campo testo libero 20
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib20 { get; set; }

    /// <summary>
    /// Campo testo libero 21
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib21 { get; set; }

    /// <summary>
    /// Campo testo libero 22
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib22 { get; set; }

    /// <summary>
    /// Campo testo libero 23
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib23 { get; set; }

    /// <summary>
    /// Campo testo libero 24
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib24 { get; set; }

    /// <summary>
    /// Campo testo libero 25
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib25 { get; set; }

    /// <summary>
    /// Campo testo libero 26
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib26 { get; set; }

    /// <summary>
    /// Campo testo libero 27
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib27 { get; set; }

    /// <summary>
    /// Campo testo libero 28
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib28 { get; set; }

    /// <summary>
    /// Campo testo libero 29
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib29 { get; set; }

    /// <summary>
    /// Campo testo libero 30
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? anc_textlib30 { get; set; }

    /// <summary>
    /// Campo numerico libero 1
    /// </summary>
    public int anc_intlib1 { get; set; }

    /// <summary>
    /// Campo numerico libero 2
    /// </summary>
    public int anc_intlib2 { get; set; }

    /// <summary>
    /// Campo numerico libero 3
    /// </summary>
    public int anc_intlib3 { get; set; }

    /// <summary>
    /// Campo numerico libero 4
    /// </summary>
    public int anc_intlib4 { get; set; }

    /// <summary>
    /// Campo numerico libero 5
    /// </summary>
    public int anc_intlib5 { get; set; }

    /// <summary>
    /// Campo numerico libero 6
    /// </summary>
    public int anc_intlib6 { get; set; }

    /// <summary>
    /// Campo numerico libero 7
    /// </summary>
    public int anc_intlib7 { get; set; }

    /// <summary>
    /// Campo numerico libero 8
    /// </summary>
    public int anc_intlib8 { get; set; }

    /// <summary>
    /// Campo numerico libero 9
    /// </summary>
    public int anc_intlib9 { get; set; }

    /// <summary>
    /// Campo numerico libero 10
    /// </summary>
    public int anc_intlib10 { get; set; }

    /// <summary>
    /// Campo numerico libero 11
    /// </summary>
    public int anc_intlib11 { get; set; }

    /// <summary>
    /// Campo numerico libero 12
    /// </summary>
    public int anc_intlib12 { get; set; }

    /// <summary>
    /// Campo numerico libero 13
    /// </summary>
    public int anc_intlib13 { get; set; }

    /// <summary>
    /// Campo numerico libero 14
    /// </summary>
    public int anc_intlib14 { get; set; }

    /// <summary>
    /// Campo numerico libero 15
    /// </summary>
    public int anc_intlib15 { get; set; }

    /// <summary>
    /// Campo numerico libero 16
    /// </summary>
    public int anc_intlib16 { get; set; }

    /// <summary>
    /// Campo numerico libero 17
    /// </summary>
    public int anc_intlib17 { get; set; }

    /// <summary>
    /// Campo numerico libero 18
    /// </summary>
    public int anc_intlib18 { get; set; }

    /// <summary>
    /// Campo numerico libero 19
    /// </summary>
    public int anc_intlib19 { get; set; }

    /// <summary>
    /// Campo numerico libero 20
    /// </summary>
    public int anc_intlib20 { get; set; }

    /// <summary>
    /// Campo numerico libero 21
    /// </summary>
    public int anc_intlib21 { get; set; }

    /// <summary>
    /// Campo numerico libero 22
    /// </summary>
    public int anc_intlib22 { get; set; }

    /// <summary>
    /// Campo numerico libero 23
    /// </summary>
    public int anc_intlib23 { get; set; }

    /// <summary>
    /// Campo numerico libero 24
    /// </summary>
    public int anc_intlib24 { get; set; }

    /// <summary>
    /// Campo numerico libero 25
    /// </summary>
    public int anc_intlib25 { get; set; }

    /// <summary>
    /// Campo numerico libero 26
    /// </summary>
    public int anc_intlib26 { get; set; }

    /// <summary>
    /// Campo numerico libero 27
    /// </summary>
    public int anc_intlib27 { get; set; }

    /// <summary>
    /// Campo numerico libero 28
    /// </summary>
    public int anc_intlib28 { get; set; }

    /// <summary>
    /// Campo numerico libero 29
    /// </summary>
    public int anc_intlib29 { get; set; }

    /// <summary>
    /// Campo numerico libero 30
    /// </summary>
    public int anc_intlib30 { get; set; }

    /// <summary>
    /// Campo money libero 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib1 { get; set; }

    /// <summary>
    /// Campo money libero 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib2 { get; set; }

    /// <summary>
    /// Campo money libero 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib3 { get; set; }

    /// <summary>
    /// Campo money libero 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib4 { get; set; }

    /// <summary>
    /// Campo money libero 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib5 { get; set; }

    /// <summary>
    /// Campo money libero 6
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib6 { get; set; }

    /// <summary>
    /// Campo money libero 7
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib7 { get; set; }

    /// <summary>
    /// Campo money libero 8
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib8 { get; set; }

    /// <summary>
    /// Campo money libero 9
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib9 { get; set; }

    /// <summary>
    /// Campo money libero 10
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib10 { get; set; }

    /// <summary>
    /// Campo money libero 11
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib11 { get; set; }

    /// <summary>
    /// Campo money libero 12
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib12 { get; set; }

    /// <summary>
    /// Campo money libero 13
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib13 { get; set; }

    /// <summary>
    /// Campo money libero 14
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib14 { get; set; }

    /// <summary>
    /// Campo money libero 15
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib15 { get; set; }

    /// <summary>
    /// Campo money libero 16
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib16 { get; set; }

    /// <summary>
    /// Campo money libero 17
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib17 { get; set; }

    /// <summary>
    /// Campo money libero 18
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib18 { get; set; }

    /// <summary>
    /// Campo money libero 19
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib19 { get; set; }

    /// <summary>
    /// Campo money libero 20
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib20 { get; set; }

    /// <summary>
    /// Campo money libero 21
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib21 { get; set; }

    /// <summary>
    /// Campo money libero 22
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib22 { get; set; }

    /// <summary>
    /// Campo money libero 23
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib23 { get; set; }

    /// <summary>
    /// Campo money libero 24
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib24 { get; set; }

    /// <summary>
    /// Campo money libero 25
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib25 { get; set; }

    /// <summary>
    /// Campo money libero 26
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib26 { get; set; }

    /// <summary>
    /// Campo money libero 27
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib27 { get; set; }

    /// <summary>
    /// Campo money libero 28
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib28 { get; set; }

    /// <summary>
    /// Campo money libero 29
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib29 { get; set; }

    /// <summary>
    /// Campo money libero 30
    /// </summary>
    [Column(TypeName = "money")]
    public decimal anc_moneylib30 { get; set; }

    /// <summary>
    /// Data costituzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? anc_datacost { get; set; }

    /// <summary>
    /// Data inizio attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? anc_dtiniatt { get; set; }

    /// <summary>
    /// Data cessazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? anc_dtcessaz { get; set; }
}
