using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("art_codart", "codditt", "instid")]
[Table("TTARTICOLE")]
public partial class TTARTICOLE
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo root
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string art_codart { get; set; } = null!;

    /// <summary>
    /// Oggetto OLE (immagine prodotto, jpg)
    /// </summary>
    public byte[]? art_ole { get; set; }
}
