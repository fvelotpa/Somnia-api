using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// relazioni vcoci budget/conti di CA
/// </summary>
[PrimaryKey("pbc_codgrua", "pbc_tipork", "pbc_coddica", "pbc_codtcdc", "pbc_escompg", "pbc_rev", "pbc_riga", "pbc_contoca", "pbc_codpcca")]
[Table("calinkpcon")]
[Index("pbc_coddica", Name = "calinkpcon_pbt_coddica")]
public partial class calinkpcon
{
    /// <summary>
    /// cod gruppo aziende
    /// </summary>
    [Key]
    public short pbc_codgrua { get; set; }

    /// <summary>
    /// Tipo Budget
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string pbc_tipork { get; set; } = null!;

    /// <summary>
    /// Cod. aggregazione budget (tabdica)
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string pbc_coddica { get; set; } = null!;

    /// <summary>
    /// cod.tipologia cdc/commessa/ecc
    /// </summary>
    [Key]
    public short pbc_codtcdc { get; set; }

    /// <summary>
    /// es. competenza di gruppo
    /// </summary>
    [Key]
    public short pbc_escompg { get; set; }

    /// <summary>
    /// revisione
    /// </summary>
    [Key]
    public short pbc_rev { get; set; }

    /// <summary>
    /// Riga budget
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pbc_riga { get; set; }

    /// <summary>
    /// conto di anagca2
    /// </summary>
    [Key]
    public int pbc_contoca { get; set; }

    /// <summary>
    /// id tipologia pdc di analitica
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string pbc_codpcca { get; set; } = null!;
}
