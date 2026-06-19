using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sessioni di Stampa Listini
/// </summary>
[PrimaryKey("codditt", "ls_opnome", "ls_sessione", "ls_conto", "ls_codart", "ls_fase", "ls_coddest")]
public partial class listse
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Operatore incaricato
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string ls_opnome { get; set; } = null!;

    /// <summary>
    /// Numero sessione (al momento non gestito)
    /// </summary>
    [Key]
    public int ls_sessione { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    [Key]
    public int ls_conto { get; set; }

    /// <summary>
    /// Cod. art.
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ls_codart { get; set; } = null!;

    /// <summary>
    /// fase (art. gest. a fasi)
    /// </summary>
    [Key]
    public short ls_fase { get; set; }

    /// <summary>
    /// Descrizione della sessione (al momento non gestito)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ls_descr { get; set; }

    /// <summary>
    /// cod. lingua (per ora non usato ...)
    /// </summary>
    public short ls_codling { get; set; }

    /// <summary>
    /// Per qta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_perqta { get; set; }

    /// <summary>
    /// Identificativo Listino 1
    /// </summary>
    public int? ls_progr1 { get; set; }

    /// <summary>
    /// Listino 1
    /// </summary>
    public short ls_listino1 { get; set; }

    /// <summary>
    /// Prezzo 1
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ls_prz1 { get; set; }

    /// <summary>
    /// Da quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_daquant1 { get; set; }

    /// <summary>
    /// A quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_aquant1 { get; set; }

    /// <summary>
    /// un. misura prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ls_unmis1 { get; set; }

    /// <summary>
    /// Cod. lavoraz.
    /// </summary>
    public short ls_codlavo1 { get; set; }

    /// <summary>
    /// Tipo (blank=generico art. C=spec.cl./F=spec.forn./ K=casella gen J=casella per cliente T=task, U=task per cliente, V=voce list.gen Z=voce list cliente P=Prevalente)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_tipo1 { get; set; } = null!;

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_dadata1 { get; set; }

    /// <summary>
    /// Data fine validità)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_adata1 { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short ls_codvalu1 { get; set; }

    /// <summary>
    /// Codice promozione
    /// </summary>
    public short ls_codpromo1 { get; set; }

    /// <summary>
    /// Il prezzo 1  è stato modificato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ls_modificato1 { get; set; }

    /// <summary>
    /// Identificativo Listino 2
    /// </summary>
    public int? ls_progr2 { get; set; }

    /// <summary>
    /// Listino 2
    /// </summary>
    public short ls_listino2 { get; set; }

    /// <summary>
    /// Prezzo 2
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ls_prz2 { get; set; }

    /// <summary>
    /// Da quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_daquant2 { get; set; }

    /// <summary>
    /// A quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_aquant2 { get; set; }

    /// <summary>
    /// un. misura prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ls_unmis2 { get; set; }

    /// <summary>
    /// Cod. lavoraz.
    /// </summary>
    public short ls_codlavo2 { get; set; }

    /// <summary>
    /// Tipo (blank=generico art. C=spec.cl./F=spec.forn./ K=casella gen J=casella per cliente T=task, U=task per cliente, V=voce list.gen Z=voce list cliente  P=Prevalente)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_tipo2 { get; set; } = null!;

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_dadata2 { get; set; }

    /// <summary>
    /// Data fine validità)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_adata2 { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short ls_codvalu2 { get; set; }

    /// <summary>
    /// Codice promozione
    /// </summary>
    public short ls_codpromo2 { get; set; }

    /// <summary>
    /// Il prezzo 2  è stato modificato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ls_modificato2 { get; set; }

    /// <summary>
    /// Identificativo Listino 3
    /// </summary>
    public int? ls_progr3 { get; set; }

    /// <summary>
    /// Listino 3
    /// </summary>
    public short ls_listino3 { get; set; }

    /// <summary>
    /// Prezzo 3
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ls_prz3 { get; set; }

    /// <summary>
    /// Da quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_daquant3 { get; set; }

    /// <summary>
    /// A quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_aquant3 { get; set; }

    /// <summary>
    /// un. misura prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ls_unmis3 { get; set; }

    /// <summary>
    /// Cod. lavoraz.
    /// </summary>
    public short ls_codlavo3 { get; set; }

    /// <summary>
    /// Tipo (blank=generico art. C=spec.cl./F=spec.forn./ K=casella gen J=casella per cliente T=task, U=task per cliente, V=voce list.gen Z=voce list cliente  P=Prevalente)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_tipo3 { get; set; } = null!;

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_dadata3 { get; set; }

    /// <summary>
    /// Data fine validità)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_adata3 { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short ls_codvalu3 { get; set; }

    /// <summary>
    /// Codice promozione
    /// </summary>
    public short ls_codpromo3 { get; set; }

    /// <summary>
    /// Il prezzo 3  è stato modificato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ls_modificato3 { get; set; }

    /// <summary>
    /// Identificativo Listino 4
    /// </summary>
    public int? ls_progr4 { get; set; }

    /// <summary>
    /// Listino 4
    /// </summary>
    public short ls_listino4 { get; set; }

    /// <summary>
    /// Prezzo 4
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ls_prz4 { get; set; }

    /// <summary>
    /// Da quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_daquant4 { get; set; }

    /// <summary>
    /// A quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_aquant4 { get; set; }

    /// <summary>
    /// un. misura prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ls_unmis4 { get; set; }

    /// <summary>
    /// Cod. lavoraz.
    /// </summary>
    public short ls_codlavo4 { get; set; }

    /// <summary>
    /// Tipo   (blank=generico art. C=spec.cl./F=spec.forn./ K=casella gen J=casella per cliente T=task, U=task per cliente, V=voce list.gen Z=voce list cliente P=Prevalente)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_tipo4 { get; set; } = null!;

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_dadata4 { get; set; }

    /// <summary>
    /// Data fine validità)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_adata4 { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short ls_codvalu4 { get; set; }

    /// <summary>
    /// Codice promozione
    /// </summary>
    public short ls_codpromo4 { get; set; }

    /// <summary>
    /// Il prezzo 4  è stato modificato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ls_modificato4 { get; set; }

    /// <summary>
    /// Identificativo Listino 5
    /// </summary>
    public int? ls_progr5 { get; set; }

    /// <summary>
    /// Listino 5
    /// </summary>
    public short ls_listino5 { get; set; }

    /// <summary>
    /// Prezzo 5
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ls_prz5 { get; set; }

    /// <summary>
    /// Da quantità 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_daquant5 { get; set; }

    /// <summary>
    /// A quantità 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_aquant5 { get; set; }

    /// <summary>
    /// un. misura prezzo 5
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ls_unmis5 { get; set; }

    /// <summary>
    /// Cod. lavoraz.
    /// </summary>
    public short ls_codlavo5 { get; set; }

    /// <summary>
    /// Tipo (blank=generico art. C=spec.cl./F=spec.forn./ K=casella gen J=casella per cliente T=task, U=task per cliente, V=voce list.gen Z=voce list cliente P=Prevalente)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_tipo5 { get; set; } = null!;

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_dadata5 { get; set; }

    /// <summary>
    /// Data fine validità)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_adata5 { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short ls_codvalu5 { get; set; }

    /// <summary>
    /// Codice promozione
    /// </summary>
    public short ls_codpromo5 { get; set; }

    /// <summary>
    /// Il prezzo 5  è stato modificato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ls_modificato5 { get; set; }

    /// <summary>
    /// Il primo prezzo è un prezzo netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_prznet1 { get; set; } = null!;

    /// <summary>
    /// Il secondo prezzo è un prezzo netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_prznet2 { get; set; } = null!;

    /// <summary>
    /// Il terzo prezzo è un prezzo netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_prznet3 { get; set; } = null!;

    /// <summary>
    /// Il quarto prezzo è un prezzo netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_prznet4 { get; set; } = null!;

    /// <summary>
    /// Il quinto prezzo è un prezzo netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_prznet5 { get; set; } = null!;

    /// <summary>
    /// sconto1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont1 { get; set; }

    /// <summary>
    /// sconto2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont2 { get; set; }

    /// <summary>
    /// sconto3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont3 { get; set; }

    /// <summary>
    /// sconto4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont4 { get; set; }

    /// <summary>
    /// sconto5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont5 { get; set; }

    /// <summary>
    /// sconto6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont6 { get; set; }

    /// <summary>
    /// Da quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scdaquant { get; set; }

    /// <summary>
    /// A quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scaquant { get; set; }

    /// <summary>
    /// Data inizio validità  (sconti)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_dadatasc { get; set; }

    /// <summary>
    /// Data fine validità  (sconti)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_adatasc { get; set; }

    /// <summary>
    /// Codice promozione  (sconti)
    /// </summary>
    public short ls_codtpro { get; set; }

    /// <summary>
    /// Tipo sconto (A=Speciale cli./art., B=Art./classe cliente, C=Cliente/classe art., D=Classe Cl./classe art., E=Generico articolo, F=Generico Cliente)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ls_tiposc { get; set; }

    /// <summary>
    /// Sconto non presente in archivio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_nuovosc { get; set; } = null!;

    /// <summary>
    /// Lo sconto 1  è stato modificato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ls_modificatosc { get; set; }

    /// <summary>
    /// secondo sconto1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont1_2 { get; set; }

    /// <summary>
    /// secondo sconto2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont2_2 { get; set; }

    /// <summary>
    /// secondo sconto3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont3_2 { get; set; }

    /// <summary>
    /// secondo sconto4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont4_2 { get; set; }

    /// <summary>
    /// secondo sconto5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont5_2 { get; set; }

    /// <summary>
    /// secondo sconto6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont6_2 { get; set; }

    /// <summary>
    /// secondo Da quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scdaquant_2 { get; set; }

    /// <summary>
    /// secondo A quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scaquant_2 { get; set; }

    /// <summary>
    /// Data inizio validità  (sconti)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_dadatasc_2 { get; set; }

    /// <summary>
    /// Data fine validità  (sconti)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_adatasc_2 { get; set; }

    /// <summary>
    /// Codice promozione  (sconti)
    /// </summary>
    public short ls_codtpro_2 { get; set; }

    /// <summary>
    /// Tipo sconto (A=Speciale cli./art., B=Art./classe cliente, C=Cliente/classe art., D=Classe Cl./classe art., E=Generico articolo, F=Generico Cliente)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ls_tiposc_2 { get; set; }

    /// <summary>
    /// Sconto non presente in archivio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_nuovosc_2 { get; set; } = null!;

    /// <summary>
    /// Lo sconto 2  è stato modificato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ls_modificatosc_2 { get; set; }

    /// <summary>
    /// Terzo sconto1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont1_3 { get; set; }

    /// <summary>
    /// Terzo sconto2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont2_3 { get; set; }

    /// <summary>
    /// Terzo sconto3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont3_3 { get; set; }

    /// <summary>
    /// Terzo sconto4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont4_3 { get; set; }

    /// <summary>
    /// Terzo sconto5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont5_3 { get; set; }

    /// <summary>
    /// Terzo sconto6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont6_3 { get; set; }

    /// <summary>
    /// Terzo Da quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scdaquant_3 { get; set; }

    /// <summary>
    /// Terzo A quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scaquant_3 { get; set; }

    /// <summary>
    /// Data inizio validità  (sconti)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_dadatasc_3 { get; set; }

    /// <summary>
    /// Data fine validità  (sconti)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_adatasc_3 { get; set; }

    /// <summary>
    /// Codice promozione  (sconti)
    /// </summary>
    public short ls_codtpro_3 { get; set; }

    /// <summary>
    /// Tipo sconto (A=Speciale cli./art., B=Art./classe cliente, C=Cliente/classe art., D=Classe Cl./classe art., E=Generico articolo, F=Generico Cliente)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ls_tiposc_3 { get; set; }

    /// <summary>
    /// Sconto non presente in archivio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_nuovosc_3 { get; set; } = null!;

    /// <summary>
    /// Lo sconto 3  è stato modificato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ls_modificatosc_3 { get; set; }

    /// <summary>
    /// Quarto sconto1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont1_4 { get; set; }

    /// <summary>
    /// Quarto sconto2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont2_4 { get; set; }

    /// <summary>
    /// Quarto sconto3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont3_4 { get; set; }

    /// <summary>
    /// Quarto sconto4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont4_4 { get; set; }

    /// <summary>
    /// Quarto sconto5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont5_4 { get; set; }

    /// <summary>
    /// Quarto sconto6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scont6_4 { get; set; }

    /// <summary>
    /// Quarto Da quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scdaquant_4 { get; set; }

    /// <summary>
    /// Quarto A quantità (sconti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ls_scaquant_4 { get; set; }

    /// <summary>
    /// Data inizio validità  (sconti)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_dadatasc_4 { get; set; }

    /// <summary>
    /// Data fine validità  (sconti)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_adatasc_4 { get; set; }

    /// <summary>
    /// Codice promozione  (sconti)
    /// </summary>
    public short ls_codtpro_4 { get; set; }

    /// <summary>
    /// Tipo sconto (A=Speciale cli./art., B=Art./classe cliente, C=Cliente/classe art., D=Classe Cl./classe art., E=Generico articolo, F=Generico Cliente)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? ls_tiposc_4 { get; set; }

    /// <summary>
    /// Sconto non presente in archivio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ls_nuovosc_4 { get; set; } = null!;

    /// <summary>
    /// Lo sconto 4  è stato modificato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ls_modificatosc_4 { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_ultagg { get; set; }

    /// <summary>
    /// Data ultima sincronizzazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_dtorsync { get; set; }

    /// <summary>
    /// Data validità listino\sconti
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ls_dtvalidita { get; set; }

    /// <summary>
    /// Classe di sconto sui clienti/fornitori
    /// </summary>
    public short ls_clscan { get; set; }

    /// <summary>
    /// Classe di sconto sugli articoli
    /// </summary>
    public int ls_clscar { get; set; }

    /// <summary>
    /// Codice Destinazione
    /// </summary>
    [Key]
    public int ls_coddest { get; set; }

    /// <summary>
    /// Codice Famiglia/Linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ls_codcfam { get; set; } = null!;
}
