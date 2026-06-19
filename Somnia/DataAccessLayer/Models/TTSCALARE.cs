using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_conto", "tt_tipork", "tt_dtvaluta", "codditt")]
[Table("TTSCALARE")]
public partial class TTSCALARE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice banca
    /// </summary>
    [Key]
    public int tt_conto { get; set; }

    /// <summary>
    /// Tipo blank=normale
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipork { get; set; } = null!;

    /// <summary>
    /// Data valuta
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime tt_dtvaluta { get; set; }

    /// <summary>
    /// Saldo alla data
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_saldo { get; set; }

    /// <summary>
    /// Giorni
    /// </summary>
    public int tt_giorni { get; set; }

    /// <summary>
    /// Numeri per saldi dare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_numerid { get; set; }

    /// <summary>
    /// Numeri per saldi avere (fin qui stampa scalare)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_numeria { get; set; }

    /// <summary>
    /// Saldo dare 1.o scagl. (da qui elab interessi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_saldod1 { get; set; }

    /// <summary>
    /// Saldo dare 2.o scagl.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_saldod2 { get; set; }

    /// <summary>
    /// Saldo dare 3.o scagl.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_saldod3 { get; set; }

    /// <summary>
    /// Saldo avere 1.o scagl.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_saldoa1 { get; set; }

    /// <summary>
    /// Saldo avere 2.o scagl.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_saldoa2 { get; set; }

    /// <summary>
    /// tasso per saldi dare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_tassod1 { get; set; }

    /// <summary>
    /// tasso per saldi dare 2.o scagl
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_tassod2 { get; set; }

    /// <summary>
    /// tasso per saldi dare 3.o scagl.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_tassod3 { get; set; }

    /// <summary>
    /// tasso per saldi avere
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_tassoa1 { get; set; }

    /// <summary>
    /// tasso per saldi avere oltre fido
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_tassoa2 { get; set; }

    /// <summary>
    /// interessi saldi dare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_numd1 { get; set; }

    /// <summary>
    /// interessi saldi dare 2.o scagl.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_numd2 { get; set; }

    /// <summary>
    /// interessi saldi dare 3.o scagl.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_numd3 { get; set; }

    /// <summary>
    /// interessi saldi avere
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_numa1 { get; set; }

    /// <summary>
    /// interessi saldi avere oltre fido
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_numa2 { get; set; }

    /// <summary>
    /// interessi saldi dare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_interd1 { get; set; }

    /// <summary>
    /// interessi saldi dare 2.o scagl.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_interd2 { get; set; }

    /// <summary>
    /// interessi saldi dare 3.o scagl.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_interd3 { get; set; }

    /// <summary>
    /// interessi saldi avere
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_intera1 { get; set; }

    /// <summary>
    /// interessi saldi avere oltre fido
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_intera2 { get; set; }
}
