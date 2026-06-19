using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Relazioni Sconti/provvigioni
/// </summary>
[PrimaryKey("tb_codscpr", "codditt")]
[Table("tabscpr")]
public partial class tabscpr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. relazione
    /// </summary>
    [Key]
    public int tb_codscpr { get; set; }

    /// <summary>
    /// Descrizione relazione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_desscpr { get; set; }

    /// <summary>
    /// Listino base
    /// </summary>
    public short tb_lisscpr { get; set; }

    /// <summary>
    /// Da sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dasco_1 { get; set; }

    /// <summary>
    /// Da sconto (2)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dasco_2 { get; set; }

    /// <summary>
    /// Da sconto (3)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dasco_3 { get; set; }

    /// <summary>
    /// Da sconto (4)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dasco_4 { get; set; }

    /// <summary>
    /// Da sconto (5)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dasco_5 { get; set; }

    /// <summary>
    /// Da sconto (6)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dasco_6 { get; set; }

    /// <summary>
    /// Da sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dasco_7 { get; set; }

    /// <summary>
    /// Da sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dasco_8 { get; set; }

    /// <summary>
    /// Da sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dasco_9 { get; set; }

    /// <summary>
    /// Da sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dasco_10 { get; set; }

    /// <summary>
    /// Da sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dasco_11 { get; set; }

    /// <summary>
    /// Da sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dasco_12 { get; set; }

    /// <summary>
    /// A sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_asco_1 { get; set; }

    /// <summary>
    /// A sconto (2)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_asco_2 { get; set; }

    /// <summary>
    /// A sconto (3)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_asco_3 { get; set; }

    /// <summary>
    /// A sconto (4)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_asco_4 { get; set; }

    /// <summary>
    /// A sconto (5)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_asco_5 { get; set; }

    /// <summary>
    /// A sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_asco_6 { get; set; }

    /// <summary>
    /// A sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_asco_7 { get; set; }

    /// <summary>
    /// A sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_asco_8 { get; set; }

    /// <summary>
    /// A sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_asco_9 { get; set; }

    /// <summary>
    /// A sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_asco_10 { get; set; }

    /// <summary>
    /// A sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_asco_11 { get; set; }

    /// <summary>
    /// A sconto (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_asco_12 { get; set; }

    /// <summary>
    /// Perc.Provvigione (1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pprov_1 { get; set; }

    /// <summary>
    /// Perc.Provvigione (2)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pprov_2 { get; set; }

    /// <summary>
    /// Perc.Provvigione (3)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pprov_3 { get; set; }

    /// <summary>
    /// Perc.Provvigione (4)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pprov_4 { get; set; }

    /// <summary>
    /// Perc.Provvigione (5)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pprov_5 { get; set; }

    /// <summary>
    /// Perc.Provvigione (6)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pprov_6 { get; set; }

    /// <summary>
    /// Perc.Provvigione (7)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pprov_7 { get; set; }

    /// <summary>
    /// Perc.Provvigione (8)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pprov_8 { get; set; }

    /// <summary>
    /// Perc.Provvigione (9)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pprov_9 { get; set; }

    /// <summary>
    /// Perc.Provvigione (10)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pprov_10 { get; set; }

    /// <summary>
    /// Perc.Provvigione (11)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pprov_11 { get; set; }

    /// <summary>
    /// Perc.Provvigione (12)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pprov_12 { get; set; }

    /// <summary>
    /// Per. provvigione (1) da ripartire in base all&apos;effettiva % di sconto aplicata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pripa_1 { get; set; }

    /// <summary>
    /// Per. provvigione (2) da ripartire in base all&apos;effettiva % di sconto aplicata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pripa_2 { get; set; }

    /// <summary>
    /// Per. provvigione (3) da ripartire in base all&apos;effettiva % di sconto aplicata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pripa_3 { get; set; }

    /// <summary>
    /// Per. provvigione (4) da ripartire in base all&apos;effettiva % di sconto aplicata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pripa_4 { get; set; }

    /// <summary>
    /// Per. provvigione (5) da ripartire in base all&apos;effettiva % di sconto aplicata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pripa_5 { get; set; }

    /// <summary>
    /// Per. provvigione (6) da ripartire in base all&apos;effettiva % di sconto aplicata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pripa_6 { get; set; }

    /// <summary>
    /// Per. provvigione (7) da ripartire in base all&apos;effettiva % di sconto aplicata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pripa_7 { get; set; }

    /// <summary>
    /// Per. provvigione (8) da ripartire in base all&apos;effettiva % di sconto aplicata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pripa_8 { get; set; }

    /// <summary>
    /// Per. provvigione (9) da ripartire in base all&apos;effettiva % di sconto aplicata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pripa_9 { get; set; }

    /// <summary>
    /// Per. provvigione (10) da ripartire in base all&apos;effettiva % di sconto aplicata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pripa_10 { get; set; }

    /// <summary>
    /// Per. provvigione (11) da ripartire in base all&apos;effettiva % di sconto aplicata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pripa_11 { get; set; }

    /// <summary>
    /// Per. provvigione (12) da ripartire in base all&apos;effettiva % di sconto aplicata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pripa_12 { get; set; }
}
