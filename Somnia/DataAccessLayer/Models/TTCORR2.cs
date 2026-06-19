using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "tt_giorno", "tt_riga")]
[Table("TTCORR2")]
public partial class TTCORR2
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// giorno
    /// </summary>
    [Key]
    public short tt_giorno { get; set; }

    /// <summary>
    /// riga progressiva nel giorno
    /// </summary>
    [Key]
    public int tt_riga { get; set; }

    /// <summary>
    /// cod. conto (anagra)
    /// </summary>
    public int tt_conto { get; set; }

    /// <summary>
    /// importo della contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo { get; set; }

    /// <summary>
    /// descr. del conto (an_descr1)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tt_desconto { get; set; } = null!;
}
