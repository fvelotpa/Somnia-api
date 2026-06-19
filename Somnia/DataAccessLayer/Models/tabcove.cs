using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Contropartite Vendite/Acquisti
/// </summary>
[PrimaryKey("tb_codcove", "codditt")]
[Table("tabcove")]
public partial class tabcove
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Contropartita
    /// </summary>
    [Key]
    public short tb_codcove { get; set; }

    /// <summary>
    /// Conto di contropartita CG
    /// </summary>
    public int tb_concove { get; set; }

    /// <summary>
    /// Descrizione Contropartita
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descove { get; set; }

    /// <summary>
    /// Conto di CA associata
    /// </summary>
    public int tb_concova { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descova { get; set; }

    /// <summary>
    /// Conto di CA associata (solo per ca-dc, conto in dare, destinazione, nei trasferimenti (keymag riga 2))
    /// </summary>
    public int tb_concova2 { get; set; }

    /// <summary>
    /// Conto di CA per conto di giro (es. fatture da ric, fatt da emettere, ecc)
    /// </summary>
    public int tb_concovag { get; set; }
}
