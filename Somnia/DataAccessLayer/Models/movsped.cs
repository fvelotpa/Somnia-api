using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ms_anno", "ms_progr", "ms_riga")]
[Table("movsped")]
[Index("codditt", "ms_tiporkimp", "ms_annoimp", "ms_serieimp", "ms_numimp", Name = "IX_movsped_imp")]
[Index("codditt", "ms_tiporkord", "ms_annoord", "ms_serieord", "ms_numord", Name = "IX_movsped_ord")]
public partial class movsped
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ms_anno { get; set; }

    /// <summary>
    /// ID progressivo
    /// </summary>
    [Key]
    public int ms_progr { get; set; }

    /// <summary>
    /// ID riga
    /// </summary>
    [Key]
    public int ms_riga { get; set; }

    /// <summary>
    /// tipo rk dell&apos;impegno associato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ms_tiporkimp { get; set; } = null!;

    /// <summary>
    /// Anno dell&apos;impegno associato
    /// </summary>
    public short ms_annoimp { get; set; }

    /// <summary>
    /// Serie dell&apos;impegno associato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ms_serieimp { get; set; } = null!;

    /// <summary>
    /// Numero dell&apos;impegno associato
    /// </summary>
    public int ms_numimp { get; set; }

    /// <summary>
    /// Riga dell&apos;impegno associato
    /// </summary>
    public int ms_rigaimp { get; set; }

    /// <summary>
    /// Tipork dell&apos;OF/NP associato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ms_tiporkord { get; set; } = null!;

    /// <summary>
    /// Anno dell&apos;OF/NP associato
    /// </summary>
    public short ms_annoord { get; set; }

    /// <summary>
    /// Serie dell&apos;OF/NP associato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ms_serieord { get; set; } = null!;

    /// <summary>
    /// Numero dell&apos;OF/NP associato
    /// </summary>
    public int ms_numord { get; set; }

    /// <summary>
    /// Riga dell&apos;OF/NP associato
    /// </summary>
    public int ms_rigaord { get; set; }
}
