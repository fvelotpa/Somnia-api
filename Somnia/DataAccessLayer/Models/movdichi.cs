using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Chiavi composiz./ Righe distinta base
/// </summary>
[PrimaryKey("mdc_coddb", "mdc_riga", "mdc_codchia", "mdc_valchia", "codditt")]
[Table("movdichi")]
[Index("mdc_codchia", "mdc_coddb", Name = "movdichi_md_keysec")]
[Index("mdc_coddb", "mdc_codchia", Name = "movdichi_md_keyter")]
public partial class movdichi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. distinta base
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string mdc_coddb { get; set; } = null!;

    /// <summary>
    /// progressivo riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdc_riga { get; set; }

    /// <summary>
    /// cod.chiave di percorso
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string mdc_codchia { get; set; } = null!;

    /// <summary>
    /// valore chiave di percorso
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string mdc_valchia { get; set; } = null!;
}
