using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Causali contabilità analitica
/// </summary>
[Table("tabcaca")]
[Index("tb_descaca", Name = "tabcaca_keysec")]
public partial class tabcaca
{
    /// <summary>
    /// cod. causale CA
    /// </summary>
    [Key]
    public short tb_codcaca { get; set; }

    /// <summary>
    /// descrizione causale C.A.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_descaca { get; set; } = null!;

    /// <summary>
    /// tipo causale : N=Normale-origin. L=localizz X=ribaltamento I=integrazione bilancio(rate/risc/amm) A=attribuzione/assorbimento costi/ricavi tra centri S= saldo iniz R=riap conti Z=chius conti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocaca { get; set; } = null!;

    /// <summary>
    /// partita doppia Dare/avere : E= dare e avere D=solo dare A=solo avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_pdoppia { get; set; } = null!;

    /// <summary>
    /// Dare : centro S/N/  Si, no, opzionale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dcena { get; set; } = null!;

    /// <summary>
    /// Dare : linea/prodotto S/N/  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dcfam { get; set; } = null!;

    /// <summary>
    /// Dare : commessa e wbs  S/N/  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dcomm { get; set; } = null!;

    /// <summary>
    /// Dare : divisione  S/N/C/  Si, no, da centro,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ddivi { get; set; } = null!;

    /// <summary>
    /// Dare : negozio , stabilim. filiale  S/N/M  Si, no,  da Magazzino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dstab { get; set; } = null!;

    /// <summary>
    /// Dare : qta S/N  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dqta { get; set; } = null!;

    /// <summary>
    /// Dare : Valore S/N  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dval { get; set; } = null!;

    /// <summary>
    /// Dare : conto, 0= da contropartita/automatismi  (solo se codppca &lt;&gt; blank)
    /// </summary>
    public int tb_dcontoca { get; set; }

    /// <summary>
    /// Avere : centro S/N  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_acena { get; set; } = null!;

    /// <summary>
    /// Avere : linea/prodotto S/N/  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_acfam { get; set; } = null!;

    /// <summary>
    /// Avere : commessa e wbs  S/N/  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_acomm { get; set; } = null!;

    /// <summary>
    /// Avere : divisione  S/N//C/  Si, no,  da centro,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_adivi { get; set; } = null!;

    /// <summary>
    /// Avere : negozio , stabilim. filiale  S/N/M  Si, no,  da Magazzino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_astab { get; set; } = null!;

    /// <summary>
    /// Avere : qta S/N  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aqta { get; set; } = null!;

    /// <summary>
    /// Avere : Valore S/N  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aval { get; set; } = null!;

    /// <summary>
    /// Avere : conto, 0= da contropartita/automatismi (solo se codppca &lt;&gt; blank)
    /// </summary>
    public int tb_acontoca { get; set; }

    /// <summary>
    /// Cod. piano dei conti di analitica (blank = indipendente dal pdc)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcca { get; set; } = null!;

    /// <summary>
    /// Dare : E&apos; da controllare ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dcontr { get; set; } = null!;

    /// <summary>
    /// Avere : E&apos; da controllare ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_acontr { get; set; } = null!;

    /// <summary>
    /// Dare : qta  prodotto S/N  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dqtapr { get; set; } = null!;

    /// <summary>
    /// Avere : qta prodotto  S/N  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aqtapr { get; set; } = null!;

    /// <summary>
    /// Dare : cod articolo/prodotto e fase S/N/P/  Si, no, il cod. padre,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dcodart { get; set; } = null!;

    /// <summary>
    /// Avere : cod articolo/prodotto e fase S/N/P/  Si, no, il cod. padre,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_acodart { get; set; } = null!;

    /// <summary>
    /// Dare : cliente  S/N/  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dcodcli { get; set; } = null!;

    /// <summary>
    /// Avere : cliente  S/N/  Si, no,
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_acodcli { get; set; } = null!;

    /// <summary>
    /// E&apos; una registrazione di storno ? (per la gestione di lavmano)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_isstorno { get; set; } = null!;

    /// <summary>
    /// cod. causale CA inversa
    /// </summary>
    public short tb_codcainv { get; set; }
}
