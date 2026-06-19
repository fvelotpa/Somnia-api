using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Richieste di supporto
/// </summary>
[PrimaryKey("rs_codrs", "codditt")]
[Table("ricsupp")]
public partial class ricsupp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. rich. di supporto
    /// </summary>
    [Key]
    public int rs_codrs { get; set; }

    /// <summary>
    /// Cod. posizione assist.
    /// </summary>
    public int rs_codpa { get; set; }

    /// <summary>
    /// Cod. cliente
    /// </summary>
    public int rs_conto { get; set; }

    /// <summary>
    /// Cod. tipo richiesta (1=rich.; 2=segn.bug; 3=rich.impl/migl.  4=altro )
    /// </summary>
    public short rs_tipo { get; set; }

    /// <summary>
    /// Nome operatore ricevente
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string rs_operat { get; set; } = null!;

    /// <summary>
    /// Data apertura della richiesta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rs_datric { get; set; }

    /// <summary>
    /// Tipo apertura richiesta
    /// </summary>
    public short rs_tipoap { get; set; }

    /// <summary>
    /// Nome persona richiedente
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? rs_persona { get; set; }

    /// <summary>
    /// Descriz. richiesta
    /// </summary>
    [Unicode(false)]
    public string? rs_descr { get; set; }

    /// <summary>
    /// Data chiusura richiesta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rs_datchiu { get; set; }

    /// <summary>
    /// Status rich. assist. : 1=chiamare 2=aspettare chiamata 3=intervenire 8 = non risolto 9 =risolto
    /// </summary>
    public short rs_status { get; set; }

    /// <summary>
    /// Nome operatore destinat.
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string rs_opdest { get; set; } = null!;

    /// <summary>
    /// Nome programma
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string rs_nomprog { get; set; } = null!;
}
