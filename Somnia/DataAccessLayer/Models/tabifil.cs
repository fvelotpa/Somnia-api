using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tb_codifil", "tb_child")]
[Table("tabifil")]
public partial class tabifil
{
    /// <summary>
    /// Cod. impostazione
    /// </summary>
    [Key]
    public short tb_codifil { get; set; }

    /// <summary>
    /// child a cui è agganciata l&apos;impostazione (es bnmgsche)
    /// </summary>
    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string tb_child { get; set; } = null!;

    /// <summary>
    /// Descrizione impostazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desifil { get; set; }

    /// <summary>
    /// utenti che possono utilizzare l&apos;impostazione: &quot; &quot;: tutti, &quot;S&quot; = solo quelli elencati in tb_users, &quot;N&quot; = tutti eccetto quelli indicati in tb_users
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_filtriut { get; set; } = null!;

    /// <summary>
    /// Utenti ammessi / non ammessi all&apos;utilizzo dell&apos;impostazione separati da &apos;;&apos;
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_users { get; set; }

    /// <summary>
    /// ditte che possono utilizzare l&apos;impostazione: &quot; &quot;: tutte, &quot;S&quot; = solo quelle elencate in tb_ditte, &quot;N&quot; = tutte eccetto quelle indicati in tb_ditte
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_filtriditta { get; set; } = null!;

    /// <summary>
    /// ditte ammesse / non ammesse all&apos;utilizzo dell&apos;impostazione separate da &apos;;&apos;
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_ditte { get; set; }

    /// <summary>
    /// Filtro della form che contiene il filtro
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_form { get; set; } = null!;
}
