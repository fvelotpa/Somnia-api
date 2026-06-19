using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "pg_tipork", "pg_anno", "pg_serie", "pg_numdoc", "pg_riga")]
[Table("TTFEDATIPAG")]
public partial class TTFEDATIPAG
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string pg_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short pg_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string pg_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int pg_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int pg_riga { get; set; }

    /// <summary>
    /// 2.4.1   &lt;CondizioniPagamento&gt;
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? pg_condpag { get; set; }

    /// <summary>
    /// 2.4.2.1   &lt;Beneficiario&gt;
    /// </summary>
    [StringLength(200)]
    [Unicode(false)]
    public string? pg_benef { get; set; }

    /// <summary>
    /// 2.4.2.2   &lt;ModalitaPagamento&gt;
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? pg_modpag { get; set; }

    /// <summary>
    /// 2.4.2.3   &lt;DataRiferimentoTerminiPagamento&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pg_datarif { get; set; }

    /// <summary>
    /// 2.4.2.4   &lt;GiorniTerminiPagamento&gt;
    /// </summary>
    public short pg_ggterm { get; set; }

    /// <summary>
    /// 2.4.2.5   &lt;DataScadenzaPagamento&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pg_datascad { get; set; }

    /// <summary>
    /// 2.4.2.6   &lt;ImportoPagamento&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal pg_importo { get; set; }

    /// <summary>
    /// 2.4.2.7   &lt;CodUfficioPostale&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? pg_uffpptt { get; set; }

    /// <summary>
    /// 2.4.2.8   &lt;CognomeQuietanzante&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? pg_cognome { get; set; }

    /// <summary>
    /// 2.4.2.9   &lt;NomeQuietanzante&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? pg_nome { get; set; }

    /// <summary>
    /// 2.4.2.10   &lt;CFQuietanzante&gt;
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? pg_codfisc { get; set; }

    /// <summary>
    /// 2.4.2.11   &lt;TitoloQuietanzante&gt;
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? pg_titolo { get; set; }

    /// <summary>
    /// 2.4.2.12   &lt;IstitutoFinanziario&gt;
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? pg_istituto { get; set; }

    /// <summary>
    /// 2.4.2.13   &lt;IBAN&gt;
    /// </summary>
    [StringLength(34)]
    [Unicode(false)]
    public string? pg_iban { get; set; }

    /// <summary>
    /// 2.4.2.14   &lt;ABI&gt;
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? pg_abi { get; set; }

    /// <summary>
    /// 2.4.2.15   &lt;CAB&gt;
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? pg_cab { get; set; }

    /// <summary>
    /// 2.4.2.16   &lt;BIC&gt;
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? pg_bic { get; set; }

    /// <summary>
    /// 2.4.2.17   &lt;ScontoPagamentoAnticipato&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal pg_scopagant { get; set; }

    /// <summary>
    /// 2.4.2.18   &lt;DataLimitePagamentoAnticipato&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pg_datalimite { get; set; }

    /// <summary>
    /// 2.4.2.19   &lt;PenalitaPagamentiRitardati&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal pg_penalita { get; set; }

    /// <summary>
    /// 2.4.2.20   &lt;DataDecorrenzaPenale&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pg_datapenale { get; set; }

    /// <summary>
    /// 2.4.2.21   &lt;CodicePagamento&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? pg_codpaga { get; set; }
}
