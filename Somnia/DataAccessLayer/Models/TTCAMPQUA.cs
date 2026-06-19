using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ct_codpqua", "ct_ncampo", "codditt")]
[Table("TTCAMPQUA")]
public partial class TTCAMPQUA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. tabella parametri aualità lotto (=sottogruppo merc)
    /// </summary>
    [Key]
    public short ct_codpqua { get; set; }

    /// <summary>
    /// Indice del combo
    /// </summary>
    [Key]
    public short ct_ncampo { get; set; }

    /// <summary>
    /// Descr. campo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ct_descamp { get; set; }

    /// <summary>
    /// Tipo di campo (7=double, 8=data 10=stringa 20=combo)
    /// </summary>
    public short ct_tipcamp { get; set; }
}
