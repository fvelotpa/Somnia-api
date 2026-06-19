using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "mdt_coddb", "mdt_riga", "mdt_rigaa")]
[Table("movdistt")]
public partial class movdistt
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
    public string mdt_coddb { get; set; } = null!;

    /// <summary>
    /// progressivo riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdt_riga { get; set; }

    /// <summary>
    /// progressivo successivo
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mdt_rigaa { get; set; }

    /// <summary>
    /// taglia del padre
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mdt_tctagliap { get; set; } = null!;

    /// <summary>
    /// indice taglia del padre
    /// </summary>
    public short mdt_tcindtaglp { get; set; }

    /// <summary>
    /// taglia del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mdt_tctagliaf { get; set; } = null!;

    /// <summary>
    /// indice taglia del figlio
    /// </summary>
    public short mdt_tcindtaglf { get; set; }

    /// <summary>
    /// variante del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string mdt_tccodvarf { get; set; } = null!;
}
