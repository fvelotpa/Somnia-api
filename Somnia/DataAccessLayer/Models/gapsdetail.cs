using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Gestione Avanzata Prezzi Sconti
/// </summary>
[PrimaryKey("codditt", "gad_codgaps", "gad_progr")]
[Table("gapsdetail")]
public partial class gapsdetail
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Catalogo
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string gad_codgaps { get; set; } = null!;

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int gad_progr { get; set; }

    /// <summary>
    /// Tipo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string gad_tipo { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? gad_codart { get; set; }

    /// <summary>
    /// Fase
    /// </summary>
    public short gad_fase { get; set; }

    /// <summary>
    /// Codice Famiglia/linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? gad_famprod { get; set; }

    /// <summary>
    /// Codice Gruppo Merceologico
    /// </summary>
    public short gad_gruppo { get; set; }

    /// <summary>
    /// Codice Sottogruppo Merceologico
    /// </summary>
    public short gad_sotgru { get; set; }

    /// <summary>
    /// Cod. classificazione articolo 1
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? gad_codcla1 { get; set; }

    /// <summary>
    /// Cod. classificazione articolo 2
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? gad_codcla2 { get; set; }

    /// <summary>
    /// Cod. classificazione articolo 3
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? gad_codcla3 { get; set; }

    /// <summary>
    /// Cod. classificazione articolo 4
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? gad_codcla4 { get; set; }

    /// <summary>
    /// Cod. classificazione articolo 5
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? gad_codcla5 { get; set; }

    /// <summary>
    /// Prezzo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal gad_prezzo { get; set; }

    /// <summary>
    /// Classe di sconto sugli articoli
    /// </summary>
    public int gad_clscar { get; set; }

    /// <summary>
    /// Sconto 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_scont1 { get; set; }

    /// <summary>
    /// Sconto 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_scont2 { get; set; }

    /// <summary>
    /// Sconto 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_scont3 { get; set; }

    /// <summary>
    /// Sconto 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_scont4 { get; set; }

    /// <summary>
    /// Sconto 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_scont5 { get; set; }

    /// <summary>
    /// Sconto 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_scont6 { get; set; }

    /// <summary>
    /// Data inizio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime gad_datini { get; set; }

    /// <summary>
    /// Data fine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime gad_datscad { get; set; }

    /// <summary>
    /// Unintà di misura (&apos; &apos; =  qualsiasi unità di misura)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string gad_unmis { get; set; } = null!;

    /// <summary>
    /// Da quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_daquant { get; set; }

    /// <summary>
    /// A quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_aquant { get; set; }

    /// <summary>
    /// Data ultima modifica
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime gad_ultagg { get; set; }

    /// <summary>
    /// Considera provvigioni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string gad_consprovv { get; set; } = null!;

    /// <summary>
    /// Perc. di provvigione agente 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_provv1 { get; set; }

    /// <summary>
    /// Valore provvigione agente 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal gad_vprovv1 { get; set; }

    /// <summary>
    /// Perc. di provvigione agente 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_provv2 { get; set; }

    /// <summary>
    /// Valore provvigione agente 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal gad_vprovv2 { get; set; }

    /// <summary>
    /// Perc. di provvigione agente 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_provv3 { get; set; }

    /// <summary>
    /// Valore provvigione agente 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal gad_vprovv3 { get; set; }

    /// <summary>
    /// Perc. di provvigione agente 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_provv4 { get; set; }

    /// <summary>
    /// Valore provvigione agente 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal gad_vprovv4 { get; set; }

    /// <summary>
    /// Perc. di provvigione agente 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_provv5 { get; set; }

    /// <summary>
    /// Valore provvigione agente 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal gad_vprovv5 { get; set; }

    /// <summary>
    /// Considera sconto a valore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string gad_conssconv { get; set; } = null!;

    /// <summary>
    /// Sconto a valore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gad_scontv { get; set; }
}
