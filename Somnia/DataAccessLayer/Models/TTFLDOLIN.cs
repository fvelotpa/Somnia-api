using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ttl_nodoidl", "instid", "codditt", "ttl_nodoidr")]
[Table("TTFLDOLIN")]
public partial class TTFLDOLIN
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// id nodo left
    /// </summary>
    [Key]
    public int ttl_nodoidl { get; set; }

    /// <summary>
    /// id nodo right
    /// </summary>
    [Key]
    public int ttl_nodoidr { get; set; }

    /// <summary>
    /// attributo per disegno grafico (da vedere..) (es. tipio tratteggio)
    /// </summary>
    public int ttl_attrib { get; set; }
}
