using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("qli_codssmo", "qli_numutda", "qli_numuta", "qli_tipochiave", "qli_codsspr", "codditt")]
[Table("nqlistino")]
public partial class nqlistino
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Prodotto
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string qli_codsspr { get; set; } = null!;

    /// <summary>
    /// tipo di modulo (es BX/BE/WX/WE)
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string qli_tipochiave { get; set; } = null!;

    /// <summary>
    /// cod. modulo (es. cog opp bundle 93)
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string qli_codssmo { get; set; } = null!;

    /// <summary>
    /// numero utenti da (es. : 5 )
    /// </summary>
    [Key]
    public int qli_numutda { get; set; }

    /// <summary>
    /// numero utenti a(es : 9)
    /// </summary>
    [Key]
    public int qli_numuta { get; set; }

    /// <summary>
    /// prezzo del canone
    /// </summary>
    [Column(TypeName = "money")]
    public decimal qli_canone { get; set; }

    /// <summary>
    /// prezzo del licenza
    /// </summary>
    [Column(TypeName = "money")]
    public decimal qli_licenza { get; set; }

    /// <summary>
    /// prezzo del canone ut aggiuntivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal qli_canoneuag { get; set; }

    /// <summary>
    /// prezzo del licenza ut aggiuntivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal qli_licenzauag { get; set; }

    /// <summary>
    /// tipo di bca=bonus sul canone di asssistenza  , defualt 3 mesi (es. &quot;3&quot;, &quot;ANSUC&quot; , ecc)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string qli_bca { get; set; } = null!;
}
