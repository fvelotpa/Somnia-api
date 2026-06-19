using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Promozioni
/// </summary>
[PrimaryKey("tb_codrepr", "codditt")]
[Table("tabrepr")]
public partial class tabrepr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice promozione
    /// </summary>
    [Key]
    public int tb_codrepr { get; set; }

    /// <summary>
    /// Descrizione promozione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desrepr { get; set; }

    /// <summary>
    /// Tipo promozione : V=ptiVal;Q=ptiQta;P=scRiga%;L=listinoRiga;T=scPiede%;U=scPiedeVal;M=MxNsemp;N=MxNmista;O=omgValDoc;F=omgValFiltri;A=omgArtPred;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipopr { get; set; } = null!;

    /// <summary>
    /// Data inizio validità promozione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datini { get; set; }

    /// <summary>
    /// Data fine validità promozione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datfin { get; set; }

    /// <summary>
    /// Valida di lunedì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fllun { get; set; } = null!;

    /// <summary>
    /// Valida di martedì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flmar { get; set; } = null!;

    /// <summary>
    /// Valida di mercoledì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flmer { get; set; } = null!;

    /// <summary>
    /// Valida di giovedì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flgio { get; set; } = null!;

    /// <summary>
    /// Valida di venerdì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flven { get; set; } = null!;

    /// <summary>
    /// Valida di sabato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flsab { get; set; } = null!;

    /// <summary>
    /// Valida di domenica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fldom { get; set; } = null!;

    /// <summary>
    /// Ora inizio validità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orini { get; set; }

    /// <summary>
    /// Ora fine validità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_orfin { get; set; }

    /// <summary>
    /// Valore minimo per omaggio/sconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valmin { get; set; }

    /// <summary>
    /// Quantità richiesta per accumulare tb_ptiacc punti
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_qtaric { get; set; }

    /// <summary>
    /// Valore richiesto per accumulare tb_ptiacc punti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valric { get; set; }

    /// <summary>
    /// Numero Punti da accumulare
    /// </summary>
    public int tb_ptiacc { get; set; }

    /// <summary>
    /// Numero di volte in cui è applicabile la promozione
    /// </summary>
    public int tb_npromo { get; set; }

    /// <summary>
    /// Numero di volte in cui è applicabile la promozione per documento
    /// </summary>
    public int tb_nprdoc { get; set; }

    /// <summary>
    /// Numero di volte in cui è applicabile la promozione per cliente
    /// </summary>
    public int tb_nprclie { get; set; }

    /// <summary>
    /// Articolo omaggio
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_artomg { get; set; }

    /// <summary>
    /// Quantità di tb_artomg in omaggio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_artqta { get; set; }

    /// <summary>
    /// Lista selezionata articoli omaggio
    /// </summary>
    public short tb_lsaromg { get; set; }

    /// <summary>
    /// S = Applica la promozione a tutti gli articoli
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fltutti { get; set; } = null!;

    /// <summary>
    /// Applica la promozione a singolo codice articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_codart { get; set; }

    /// <summary>
    /// Applica la promozione a lista selezionata articoli
    /// </summary>
    public short tb_codlsar { get; set; }

    /// <summary>
    /// Applica la promozione a singolo reparto (-&gt;tabrere)
    /// </summary>
    public int tb_codrere { get; set; }

    /// <summary>
    /// Applica la promozione a singolo negozio (-&gt;tabstab)
    /// </summary>
    public int tb_codstab { get; set; }

    /// <summary>
    /// Applica la promozione a singolo gruppo merceologico
    /// </summary>
    public short tb_gruppo { get; set; }

    /// <summary>
    /// Applica la promozione a singolo sottogruppo merceologico
    /// </summary>
    public int tb_sotgru { get; set; }

    /// <summary>
    /// Applica la promozione a singola famiglia
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codcfam { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tb_note { get; set; }

    /// <summary>
    /// % di sconto (mm_scontp)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_sconto { get; set; }

    /// <summary>
    /// Sconto a Valore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scontv { get; set; }

    /// <summary>
    /// Codice listino
    /// </summary>
    public short tb_codlist { get; set; }

    /// <summary>
    /// M (di MxN)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_quantm { get; set; }

    /// <summary>
    /// N (di MxN)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_quantn { get; set; }

    /// <summary>
    /// S = Annulla gli sconti 1-6 di riga
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flnosconti { get; set; } = null!;

    /// <summary>
    /// S = Applica la promozione solo se lo sconto promo supera gli sconti 1-6 di riga
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flscontsup { get; set; } = null!;

    /// <summary>
    /// % di sconto (mm_scont1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scont1 { get; set; }

    /// <summary>
    /// % di sconto (mm_scont2)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scont2 { get; set; }

    /// <summary>
    /// % di sconto (mm_scont3)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scont3 { get; set; }

    /// <summary>
    /// % di sconto (mm_scont4)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scont4 { get; set; }

    /// <summary>
    /// % di sconto (mm_scont5)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scont5 { get; set; }

    /// <summary>
    /// % di sconto (mm_scont6)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scont6 { get; set; }

    /// <summary>
    /// Prezzo per omaggi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valomg { get; set; }

    /// <summary>
    /// Cod. classificazione articolo 1
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codcla1 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articolo 2
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codcla2 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articolo 3
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codcla3 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articolo 4
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codcla4 { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione articolo 5
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codcla5 { get; set; } = null!;
}
