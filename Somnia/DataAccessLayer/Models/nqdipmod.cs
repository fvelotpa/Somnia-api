using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("qdp_codssmo", "qdp_codssmodip", "qdp_codsspr", "qdp_tipochiave", "codditt")]
[Table("nqdipmod")]
public partial class nqdipmod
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
    public string qdp_codsspr { get; set; } = null!;

    /// <summary>
    /// tipo di  chiave(es BX, BE, WX, WE) (Usati due a momento)
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string qdp_tipochiave { get; set; } = null!;

    /// <summary>
    /// cod. modulo (es. ria) codifica tecnica di wss
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string qdp_codssmo { get; set; } = null!;

    /// <summary>
    /// cod. modulo che dipende da tb_codssmo (es. cog)
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string qdp_codssmodip { get; set; } = null!;

    /// <summary>
    /// tipo di dipendenza (O = obbligatoria , C=Consigliata)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qdp_tipodip { get; set; } = null!;
}
