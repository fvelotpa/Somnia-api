using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "vlc_codabco", "vlc_valvarp")]
[Table("valabco")]
public partial class valabco
{
    /// <summary>
    /// Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Abbinamento Colori
    /// </summary>
    [Key]
    public short vlc_codabco { get; set; }

    /// <summary>
    /// Val. Variante Padre
    /// </summary>
    [Key]
    [StringLength(8)]
    [Unicode(false)]
    public string vlc_valvarp { get; set; } = null!;

    /// <summary>
    /// Val. Variante figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string vlc_valvarf { get; set; } = null!;
}
