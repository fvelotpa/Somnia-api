using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipo di operazioni sui movimenti di cassa
/// </summary>
[PrimaryKey("codditt", "tb_codreto")]
[Table("tabreto")]
public partial class tabreto
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice promozione
    /// </summary>
    [Key]
    public int tb_codreto { get; set; }

    /// <summary>
    /// Descrizione promozione
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_desreto { get; set; }

    /// <summary>
    /// Tipo movimento di cassa (V=Versa,P=Preleva,T=Trasferimento,I=IncassoCliente,D=PagamentoCliente,C=CaricareTessera,A=AzzeramentoTessera,F=TrasferimentoTessera)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipo { get; set; } = null!;

    /// <summary>
    /// Codice Causale
    /// </summary>
    public short tb_codcauc { get; set; }

    /// <summary>
    /// Da dove selezionare il conto dare (C=Cliente, F=Fisso, P=da forma di pagamento)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpcontod { get; set; } = null!;

    /// <summary>
    /// Codice conto dare
    /// </summary>
    public int tb_contod { get; set; }

    /// <summary>
    /// Da dove selezionare il conto avere (C=Cliente, F=Fisso, P=da forma di pagamento)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpcontoa { get; set; } = null!;

    /// <summary>
    /// Codice conto avere
    /// </summary>
    public int tb_contoa { get; set; }

    /// <summary>
    /// Contabilizza in automatico il movimento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_contab { get; set; } = null!;
}
